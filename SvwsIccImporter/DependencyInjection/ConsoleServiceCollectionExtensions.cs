using Microsoft.Extensions.DependencyInjection;
using SvwsIccImporter.UI.Dialog;

namespace SvwsIccImporter.DependencyInjection;

public static class ConsoleServiceCollectionExtensions
{
    public static void AddConsoleServices(this IServiceCollection collection)
    {
        collection.AddSingleton<IDialogHelper, ConsoleDialogHelper>();
    }
}