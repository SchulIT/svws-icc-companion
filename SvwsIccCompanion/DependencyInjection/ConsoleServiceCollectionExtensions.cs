using Microsoft.Extensions.DependencyInjection;
using SvwsIccCompanion.UI.Dialog;

namespace SvwsIccCompanion.DependencyInjection;

public static class ConsoleServiceCollectionExtensions
{
    public static void AddConsoleServices(this IServiceCollection collection)
    {
        collection.AddSingleton<IDialogHelper, ConsoleDialogHelper>();
    }
}