using SvwsClient.Tool.Unterricht;

namespace SvwsIccCompanion.Service
{
    public interface INameResolver
    {
        public string ResolveName(Unterricht unterricht);
    }
}
