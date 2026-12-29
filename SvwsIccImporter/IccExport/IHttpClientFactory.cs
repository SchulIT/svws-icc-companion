using System.Net.Http;

namespace SvwsIccImporter.IccExport;

public interface IHttpClientFactory
{
    public HttpClient CreateClient(string token);
}