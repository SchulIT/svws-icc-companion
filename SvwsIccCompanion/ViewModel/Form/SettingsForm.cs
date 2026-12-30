using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using CommunityToolkit.Mvvm.ComponentModel;
using SvwsIccCompanion.ViewModel.Import;

namespace SvwsIccCompanion.ViewModel.Form
{
    public partial class SettingsForm : ObservableValidator
    {
        [Required]
        [ObservableProperty]
        private string? iccEndpoint = string.Empty;

        [Required]
        [ObservableProperty]
        private string? iccToken = string.Empty;

        [Required]
        [ObservableProperty]
        private string? svwsServer = string.Empty;

        [Required]
        [ObservableProperty]
        private string? svwsSchema = string.Empty;

        [Required]
        [ObservableProperty]
        private string? svwsUsername = string.Empty;

        [ObservableProperty]
        private string? svwsPassword = string.Empty;

        [ObservableProperty]
        private bool onlyVisible = true;

        [ObservableProperty]
        private bool ignoreCertificateWarnings = false;

        [ObservableProperty]
        private bool logHttpRequests = false;

        [ObservableProperty]
        private string? loggingDirectory = string.Empty;

        public ObservableCollection<IImportTaskViewModel> DisabledImporters { get; } = [ ];
    }
}
