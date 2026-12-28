using CommunityToolkit.Mvvm.ComponentModel;
using SchulIT.IccImport;
using SchulIT.IccImport.Response;
using SchulIT.SvwsClient;
using SvwsIccImporter.Service;
using SvwsIccImporter.Settings;
using SvwsIccImporter.UI.Dialog;
using System.Threading.Tasks;
using SvwsIccImporter.SvwsClient;

namespace SvwsIccImporter.ViewModel.Import
{
    public abstract partial class ImportTaskViewModelBase : ObservableRecipient, IImportTaskViewModel
    { 
        [ObservableProperty]
        public partial TaskStatus CurrentStatus { get; set; } = TaskStatus.None;

        [ObservableProperty]
        public partial string BusyText { get; protected set; } = string.Empty;

        [ObservableProperty]
        public partial bool IsChecked { get; set; } = false;

        [ObservableProperty]
        public partial string ErrorMessage { get; protected set; } = string.Empty;

        [ObservableProperty] 
        public partial bool IsDisabled { get; protected set; } = false;

        [ObservableProperty]
        public partial string DisplayName { get; protected set; } = string.Empty;

        [ObservableProperty] 
        public partial string Identifier { get; protected set; } = string.Empty;

        protected readonly IDialogHelper dialogHelper;
        protected readonly IRestClientFactory restClientFactory;
        protected readonly IIccImporter importer;
        protected readonly ISettingsManager settingsManager;

        public ImportTaskViewModelBase(IDialogHelper dialogHelper, IRestClientFactory restClientFactory, IIccImporter importer, ISettingsManager settingsManager, string identifier, string displayName)
        {
            this.dialogHelper = dialogHelper;
            this.restClientFactory = restClientFactory;
            this.importer = importer;
            this.settingsManager = settingsManager;
            
            this.Identifier = identifier;
            this.DisplayName = displayName;

            CheckIfDisabled();
            this.settingsManager.SettingsSaved += OnSettingsSaved;
        }

        private void OnSettingsSaved(ISettingsManager manager, SettingsSavedEventArgs args)
        {
            CheckIfDisabled();
        }

        private void CheckIfDisabled()
        {
            var disabled = settingsManager.Settings.Importer.DisabledImporters;
            IsDisabled = disabled.Contains(Identifier);
        }

        public abstract Task<bool> RunAsync(Schuljahresabschnitt abschnitt);

        protected bool HandleResponse(IResponse response, IDialogHelper dialogHelper)
        {
            if (response is ImportResponse)
            {
                var importResponse = (ImportResponse)response;
                BusyText = $"{importResponse.AddedCount} hinzugefügt, {importResponse.UpdatedCount} aktualisiert, {importResponse.RemovedCount} gelöscht und {importResponse.IgnoredEntities.Count} ignoriert.";

                CurrentStatus = TaskStatus.Success;
                ErrorMessage = string.Empty;
                return true;
            }
            else if (response is ErrorResponse)
            {
                var errorResponse = (ErrorResponse)response;

                // TODO: Mitteilung anzeigen statt Exception?!
                CurrentStatus = TaskStatus.Failure;
                BusyText = "Fehler";
                ErrorMessage = errorResponse.Message;

                throw new System.Exception(errorResponse.Message);
            }

            return false;
        }
    }
}
