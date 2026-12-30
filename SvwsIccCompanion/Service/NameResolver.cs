using System.Linq;
using SvwsClient.Tool.Unterricht;

namespace SvwsIccCompanion.Service
{
    public class NameResolver : INameResolver
    {
        public string ResolveName(Unterricht unterricht)
        {
            if(unterricht.KursId == null) // Klassenunterricht
            {
                return $"{unterricht.Fach.Kuerzel}-{string.Join('-', unterricht.Klassen.Select(x => x.Name).Distinct().OrderBy(x => x))}";
            }

            return unterricht.KursName;
        }
    }
}
