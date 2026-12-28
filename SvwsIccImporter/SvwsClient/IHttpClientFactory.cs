using System.Net.Http;

namespace SvwsIccImporter.SvwsClient
{
    public interface IHttpClientFactory
    {
        public HttpClient CreateHttpClient(string username, string password, bool ignoreSslCertificate);
    }
}
