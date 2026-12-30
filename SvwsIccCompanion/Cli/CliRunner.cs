using System;
using System.CommandLine;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using SvwsIccCompanion.DependencyInjection;
using SvwsIccCompanion.ViewModel;
using SvwsIccCompanion.ViewModel.Import;

namespace SvwsIccCompanion.Cli;

public class CliRunner
{
    public static int Run(string[] args)
    {
        args = args.Skip(1).ToArray(); // Remove "--cli" from args list
        
        var collection = new ServiceCollection();
        collection.AddCommonServices();
        collection.AddConsoleServices();
        var services =  collection.BuildServiceProvider();

        var command = new RootCommand("Importiert Daten aus dem SVWS-Server ins ICC (bitte über GUI konfigurieren).");
        var importViewModels = services.GetServices<IImportTaskViewModel>();

        foreach (var viewModel in importViewModels)
        {
            var option = new Option<bool>($"--{GetCliOptionForImportModel(viewModel)}");
            option.Description = $"(Import) {viewModel.DisplayName}";

            command.Options.Add(option);
        }

        var result = command.Parse(args);

        foreach (var viewModel in importViewModels)
        {
            if (viewModel.IsDisabled)
            {
                continue;
            }

            viewModel.IsChecked = result.GetValue<bool>($"--{GetCliOptionForImportModel(viewModel)}");

            viewModel.PropertyChanged += (sender, eventArgs) =>
            {
                if (eventArgs.PropertyName != nameof(viewModel.BusyText))
                {
                    return;
                }

                if (!(sender is IImportTaskViewModel))
                {
                    return;
                }

                var actualViewModel = (IImportTaskViewModel)sender;
                
                Console.WriteLine($"[{actualViewModel.DisplayName}] {actualViewModel.BusyText}");
            };
        }

        if (args.Length == 0 || args[0] == "--help" || args[0] == "-h" || args[0] == "-?")
        {
            command.Parse("-h").Invoke();
            return 0;
        }

        if (args.Length == 0 | args[0] == "--version")
        {
            command.Parse("--version").Invoke();
            return 0;
        }
        
        var splashScreenViewModel = services.GetService<SplashScreenViewModel>();
        splashScreenViewModel.PropertyChanged += (sender, eventArgs) =>
        {
            if (eventArgs.PropertyName != splashScreenViewModel.ProgressText)
            {
                return;
            }
            
            Console.WriteLine($"[SplashScreen] {splashScreenViewModel.ProgressText}");
        };
        splashScreenViewModel.Initialize().Wait();

        var svwsViewModel = services.GetService<SvwsViewModel>();
        Console.WriteLine($"[SVWS] Hole Schulinfos aus SVWS-Datenbank");
        svwsViewModel.LoadSchoolInformation().Wait();
        Console.WriteLine($"[SVWS] Schulname: {svwsViewModel.SchoolName} / Server-Version: {svwsViewModel.ServerVersion}");

        if (!svwsViewModel.IsSupportedVersion)
        {
            Console.Error.WriteLine("[SVWS] Die Server-Version wird nicht unterstützt. Bitte den SVWS-ICC-Importer aktualisieren.");
            Environment.Exit(1);
        }
        
        var importViewModel = services.GetService<ImportViewModel>();
        Console.WriteLine("[Schuljahr] Frage aktuelles Schuljahr ab");
        importViewModel.LoadSectionsAsync().Wait();

        if (importViewModel.SelectedSection == null)
        {
            Console.Error.WriteLine("Kein aktuelles Schuljahr gefunden.");
            return 1;
        }
        
        Console.WriteLine($"[Schuljahr] Aktuelles Schuljahr: {importViewModel.SelectedSection.Abschnitt}/{importViewModel.SelectedSection.Schuljahr}");

        Console.WriteLine("[Import] Starte Import...");
        importViewModel.ImportCommand.ExecuteAsync(null).Wait();
        
        return 0;
    }

    private static string GetCliOptionForImportModel(IImportTaskViewModel viewModel)
    {
        return viewModel.Identifier
            .Replace("_", "-")
            .Replace(" ", "-");
    }
}