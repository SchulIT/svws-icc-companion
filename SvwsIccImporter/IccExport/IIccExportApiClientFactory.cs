using System.Net.Http;
using SchulIT.IccExportClient;

namespace SvwsIccImporter.IccExport;

public interface IIccExportApiClientFactory
{
    public IccExportApiClient GetClient();

    public IccExportApiClient GetClient(string baseUrl, HttpClient httpClient);
}