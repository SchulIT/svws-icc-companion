using System.Net.Http;
using SchulIT.IccExportClient;

namespace SvwsIccCompanion.IccExport;

public interface IIccExportApiClientFactory
{
    public IccExportApiClient GetClient();

    public IccExportApiClient GetClient(string baseUrl, HttpClient httpClient);
}