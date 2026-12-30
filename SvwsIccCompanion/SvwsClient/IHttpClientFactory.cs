using System.Net.Http;

namespace SvwsIccCompanion.SvwsClient
{
    public interface IHttpClientFactory
    {
        public HttpClient CreateHttpClient(string username, string password, bool ignoreSslCertificate);
    }
}
