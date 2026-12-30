using System;
using System.Threading.Tasks;

namespace SvwsIccCompanion.UI.Dialog;

public class ConsoleDialogHelper : IDialogHelper
{
    public Task ShowAsync(Dialog dialog)
    {
        Console.WriteLine($"[{dialog.Title}] {dialog.Header}");
        Console.WriteLine(dialog.Content);

        if (dialog is ErrorDialog)
        {
            var errorDialog = (ErrorDialog)dialog;
            Console.Error.WriteLine(errorDialog.Exception.Message);
            
            Environment.Exit(1);
        }
        
        return Task.CompletedTask;
    }
}