using FluentAvalonia.UI.Windowing;
using SvwsIccCompanion.ViewModel;

namespace SvwsIccCompanion.View
{
    public partial class SplashScreen : FAAppWindow
    {
        public SplashScreenViewModel ViewModel { get; }

        public SplashScreen(SplashScreenViewModel viewModel)
        {
            ViewModel = viewModel;
            DataContext = viewModel;

            InitializeComponent();
        }
    }
}