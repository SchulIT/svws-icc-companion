using System;
using System.Threading.Tasks;

namespace SvwsIccCompanion.UI
{
    public interface IDispatcherHelper
    {
        void Initialize();

        void InvokeOnUiThread(Action action);

        Task InvokeOnUiThreadAsync(Func<Task> action);
    }
}
