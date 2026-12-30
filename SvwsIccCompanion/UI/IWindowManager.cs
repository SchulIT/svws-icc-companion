using Avalonia.Controls;

namespace SvwsIccCompanion.UI
{
    public interface IWindowManager
    {
        public Window? GetFirstOpenedWindow();
    }
}
