using System.Net.Http;

namespace SvwsIccCompanion.IccExport;

public interface IHttpClientFactory
{
    public HttpClient CreateClient(string token);
}