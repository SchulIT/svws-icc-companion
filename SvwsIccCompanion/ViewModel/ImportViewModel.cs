using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SchulIT.SvwsClient;
using SvwsIccCompanion.IccImport;
using SvwsIccCompanion.Settings;
using SvwsIccCompanion.SvwsClient;
using SvwsIccCompanion.UI.Dialog;
using SvwsIccCompanion.ViewModel.Import;
using TaskStatus = SvwsIccCompanion.ViewModel.Import.TaskStatus;

namespace SvwsIccCompanion.ViewModel
{
    public partial class ImportViewModel : ObservableRecipient
    {
        #region Properties

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
        [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
        public partial bool IsBusy { get; protected set; }

        [ObservableProperty]
        public partial string BusyText { get; protected set; } = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ImportCommand))]
        public partial Schuljahresabschnitt? SelectedSection { get; set; } = null;

        public ObservableCollection<Schuljahresabschnitt> Sections { get; } = [];

        public ImportGradeMembershipsTaskViewModel GradeMembershipsViewModel { get { return importViewModels.Where(x => x is ImportGradeMembershipsTaskViewModel).Cast<ImportGradeMembershipsTaskViewModel>().First(); } }
        public ImportGradesTaskViewModel GradesViewModel { get { return importViewModels.Where(x => x is ImportGradesTaskViewModel).Cast<ImportGradesTaskViewModel>().First(); } }
        public ImportGradeTeachersTaskViewModel GradeTeachersViewModel { get { return importViewModels.Where(x => x is ImportGradeTeachersTaskViewModel).Cast<ImportGradeTeachersTaskViewModel>().First(); } }
        public ImportLearningManagementSystemsTaskViewModel LmsViewModel { get { return importViewModels.Where(x => x is ImportLearningManagementSystemsTaskViewModel).Cast<ImportLearningManagementSystemsTaskViewModel>().First(); } }
        public ImportPrivacyCategoriesTaskViewModel PrivacyCategoriesViewModel { get { return importViewModels.Where(x => x is ImportPrivacyCategoriesTaskViewModel).Cast<ImportPrivacyCategoriesTaskViewModel>().First(); } }
        public ImportStudentLearningManagementSystemsTaskViewModel StudentsLmsViewModel { get { return importViewModels.Where(x => x is ImportStudentLearningManagementSystemsTaskViewModel).Cast<ImportStudentLearningManagementSystemsTaskViewModel>().First(); } }
        public ImportStudentsTaskViewModel StudentsViewModel { get { return importViewModels.Where(x => x is ImportStudentsTaskViewModel).Cast<ImportStudentsTaskViewModel>().First(); } }
        public ImportStudyGroupMembershipTaskViewModel StudyGroupMembershipsViewModel { get { return importViewModels.Where(x => x is ImportStudyGroupMembershipTaskViewModel).Cast<ImportStudyGroupMembershipTaskViewModel>().First(); } }
        public ImportStudyGroupsTaskViewModel StudyGroupsViewModel { get { return importViewModels.Where(x => x is ImportStudyGroupsTaskViewModel).Cast<ImportStudyGroupsTaskViewModel>().First(); } }
        public ImportSubjectsTaskViewModel SubjectsViewModel { get { return importViewModels.Where(x => x is ImportSubjectsTaskViewModel).Cast<ImportSubjectsTaskViewModel>().First(); } }
        public ImportTeachersTaskViewModel TeachersViewModel { get { return importViewModels.Where(x => x is ImportTeachersTaskViewModel).Cast<ImportTeachersTaskViewModel>().First(); } }
        public ImportTuitionsTaskViewModel TuitionsViewModel { get { return importViewModels.Where(x => x is ImportTuitionsTaskViewModel).Cast<ImportTuitionsTaskViewModel>().First(); } }
        
        public SvwsViewModel SvwsViewModel { get;  }
        
        #endregion

        private CancellationTokenSource? cts;

        #region Commands

        public AsyncRelayCommand LoadSectionsCommand { get; private set; }
        public AsyncRelayCommand ImportCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        #endregion

        #region Services

        private readonly IRestClientFactory restClientFactory;
        private readonly ISettingsManager settingsManager;
        private readonly IIccImporterConfigurator importConfigurator;
        private readonly IDialogHelper dialogHelper;
        private readonly IEnumerable<IImportTaskViewModel> importViewModels;

        #endregion

        public ImportViewModel(IRestClientFactory restClientFactory, ISettingsManager settingsManager, IIccImporterConfigurator importConfigurator, IEnumerable<IImportTaskViewModel> importViewModels, SvwsViewModel svwsViewModel, IDialogHelper dialogHelper)
        {
            this.restClientFactory = restClientFactory;
            this.settingsManager = settingsManager;
            this.importConfigurator = importConfigurator;
            this.importViewModels = importViewModels;
            this.dialogHelper = dialogHelper;
            SvwsViewModel = svwsViewModel;

            ObserveImportModels();

            LoadSectionsCommand = new AsyncRelayCommand(LoadSectionsAsync);
            ImportCommand = new AsyncRelayCommand(Import, CanImport);
            CancelCommand = new RelayCommand(Cancel, CanCancel);
        }

        private void ObserveImportModels()
        {
            foreach(var viewModel in importViewModels)
            {
                viewModel.PropertyChanged += ImportViewModelPropertyChanged;
            }
        }

        private void ImportViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ImportTaskViewModelBase.IsChecked))
            {
                ImportCommand.NotifyCanExecuteChanged();
            }
        }

        public async Task LoadSectionsAsync()
        {
            try
            {
                var client = restClientFactory.GetClient();
                var stammdaten = await client.GetSchuleStammdatenAsync(settingsManager.Settings.Svws.Schema);

                Sections.Clear();
                
                foreach(var section in stammdaten.Abschnitte)
                {
                    Sections.Add(section);
                }

                SelectedSection = Sections.FirstOrDefault(x => x.Id == stammdaten.IdSchuljahresabschnitt);
            }
            catch (Exception ex)
            {
                await dialogHelper.ShowAsync(
                    new ErrorDialog
                    {
                        Title = "Fehler",
                        Header = "Fehler beim Abrufen des aktuellen Schuljahres",
                        Content = "Beim Abrufen des aktuellen Schuljahres ist ein Fehler aufgetreten",
                        Exception = ex
                    });
            }
        }

        private async Task Import()
        {
            if(SelectedSection == null)
            {
                return;
            }

            try
            {
                IsBusy = true;
                cts = new CancellationTokenSource();

                importConfigurator.Configure();

                var sortedTasks = importViewModels
                    .Where(x => x.GetType().GetCustomAttribute<Priority>() != null)
                    .OrderBy(x => x.GetType().GetCustomAttribute<Priority>().Value)
                    .ToList();

                foreach (var viewModel in sortedTasks)
                {
                    if (!viewModel.IsChecked)
                    {
                        viewModel.CurrentStatus = TaskStatus.None;
                    }
                    else
                    {
                        viewModel.CurrentStatus = TaskStatus.Pending;
                    }
                }

                foreach (var viewModel in sortedTasks.Where(x => x.IsChecked))
                {
                    if(cts.IsCancellationRequested || viewModel.IsDisabled)
                    {
                        return;
                    }

                    var isSuccessful = await viewModel.RunAsync(SelectedSection);

                    if (!isSuccessful)
                    {
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                // TODO
            }
            finally
            {
                IsBusy = false;
                cts = null;
                CancelCommand.NotifyCanExecuteChanged();
            }
        }

        private bool CanImport() => !IsBusy && SelectedSection != null && importViewModels.Any(x => x.IsChecked);

        private void Cancel()
        {
            cts?.Cancel();
        }

        private bool CanCancel() => IsBusy;
    }
}
