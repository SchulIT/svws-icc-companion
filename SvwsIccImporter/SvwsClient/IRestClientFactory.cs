using System.Net.Http;
using SchulIT.SvwsClient;

namespace SvwsIccImporter.SvwsClient
{
    public interface IRestClientFactory
    {
        public SvwsRestClient GetClient();

        public SvwsRestClient GetClient(string baseUrl, HttpClient httpClient);
    }
}
