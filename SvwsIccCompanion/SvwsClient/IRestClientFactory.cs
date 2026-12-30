using System.Net.Http;
using SvwsClient;

namespace SvwsIccCompanion.SvwsClient
{
    public interface IRestClientFactory
    {
        public SvwsPatchClient GetClient();

        public SvwsPatchClient GetClient(string baseUrl, HttpClient httpClient);
    }
}
