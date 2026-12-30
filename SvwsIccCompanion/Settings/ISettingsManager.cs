using System.Threading.Tasks;

namespace SvwsIccCompanion.Settings
{
    public interface ISettingsManager
    {
        ISettings Settings { get; }

        event SettingsSavedEventHandler SettingsSaved;

        Task LoadSettingsAsync();

        Task SaveSettingsAsync();
    }
}
