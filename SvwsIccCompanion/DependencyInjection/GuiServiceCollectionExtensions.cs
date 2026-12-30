using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Platform.Storage;
using FluentAvalonia.UI.Controls;
using Microsoft.Extensions.DependencyInjection;
using SvwsIccCompanion.UI;
using SvwsIccCompanion.UI.Dialog;

namespace SvwsIccCompanion.DependencyInjection;

public static class GuiServiceCollectionExtensions
{
    public static void AddAvaloniaGuiService(this IServiceCollection collection)
    {
        collection.AddSingleton(typeof(IFANavigationPageFactory), sp => new NavigationPageFactory(sp));
        collection.AddSingleton(typeof(IClassicDesktopStyleApplicationLifetime), sp => Application.Current.ApplicationLifetime);
        collection.AddSingleton(typeof(IStorageProvider), sp => TopLevel.GetTopLevel(sp.GetService<IClassicDesktopStyleApplicationLifetime>().MainWindow).StorageProvider);
        collection.AddSingleton<IWindowManager, WindowManager>();
        collection.AddSingleton<IDialogHelper, DialogHelper>();
    }
}