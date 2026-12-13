using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using FluentAvalonia.UI.Controls;
using Microsoft.Extensions.DependencyInjection;
using SvwsIccImporter.UI;
using SvwsIccImporter.UI.Dialog;

namespace SvwsIccImporter.DependencyInjection;

public static class GuiServiceCollectionExtensions
{
    public static void AddAvaloniaGuiService(this IServiceCollection collection)
    {
        collection.AddSingleton(typeof(IFANavigationPageFactory), sp => new NavigationPageFactory(sp));
        collection.AddSingleton(typeof(IClassicDesktopStyleApplicationLifetime), sp => Application.Current.ApplicationLifetime);
        collection.AddSingleton<IWindowManager, WindowManager>();
        collection.AddSingleton<IDialogHelper, DialogHelper>();
    }
}