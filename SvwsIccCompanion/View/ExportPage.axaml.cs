using Avalonia.Controls;
using Avalonia.Interactivity;
using SvwsIccCompanion.ViewModel;

namespace SvwsIccCompanion.View;

public partial class ExportPage : ContentPage
{
    public ExportViewModel ViewModel { get; }
    
    public ExportPage(ExportViewModel exportViewModel)
    {
        ViewModel = exportViewModel;
        DataContext = exportViewModel;
        
        InitializeComponent();

        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, RoutedEventArgs e)
    {
        await ViewModel.LoadSectionsAsync();
    }
}