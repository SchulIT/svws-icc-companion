using System.Threading.Tasks;

namespace SvwsIccCompanion.UI.Dialog
{
    public interface IDialogHelper
    {
        Task ShowAsync(Dialog dialog);
    }
}
