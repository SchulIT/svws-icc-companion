using System.Collections.Generic;

namespace SvwsIccCompanion.Settings;

public interface IImporterSettings
{
    public IList<string> DisabledImporters { get; set; }
}