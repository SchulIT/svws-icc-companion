using System.ComponentModel;
using System.Threading.Tasks;
using SchulIT.SvwsClient;

namespace SvwsIccCompanion.ViewModel.Import
{
    public interface IImportTaskViewModel : INotifyPropertyChanged
    {
        public TaskStatus CurrentStatus { get; set; }

        public string BusyText { get; }

        public bool IsChecked { set; get; }

        public Task<bool> RunAsync(Schuljahresabschnitt abschnitt);
        
        public bool IsDisabled { get; }
        
        public string DisplayName { get; }
        
        public string Identifier { get; }
    }
}
