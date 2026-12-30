using System;

namespace SvwsIccCompanion.UI.Dialog
{
    public class ErrorDialog : Dialog
    {
        public Exception? Exception { get; set; }

        public ErrorDialog()
        {
            Icon = Icon.ShieldErrorRedBar;
        }
    }
}
