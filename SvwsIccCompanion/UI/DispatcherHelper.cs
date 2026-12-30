using System;
using System.Threading.Tasks;
using Avalonia.Threading;

namespace SvwsIccCompanion.UI
{
    public class DispatcherHelper : IDispatcherHelper
    {
        private Dispatcher? dispatcher;

        public DispatcherHelper()
        {
            Initialize();
        }

        public void Initialize()
        {
            dispatcher = Dispatcher.CurrentDispatcher;
        }

        public void InvokeOnUiThread(Action action)
        {
            dispatcher?.Invoke(action);
        }

        public Task InvokeOnUiThreadAsync(Func<Task> action)
        {
            return dispatcher?.InvokeAsync(action);
        }
    }
}
