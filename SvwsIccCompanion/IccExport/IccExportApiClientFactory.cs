using System;
using System.Net.Http;
using SchulIT.IccExportClient;
using SvwsIccCompanion.Settings;

namespace SvwsIccCompanion.IccExport;

public class IccExportApiClientFactory : IIccExportApiClientFactory
{
    private readonly ISettingsManager settingsManager;
    private readonly IHttpClientFactory httpClientFactory;

    public IccExportApiClientFactory(ISettingsManager settingsManager, IHttpClientFactory httpClientFactory)
    {
        this.settingsManager = settingsManager;
        this.httpClientFactory = httpClientFactory;
    }
    
    public IccExportApiClient GetClient()
    {
        if (string.IsNullOrEmpty(settingsManager.Settings.Icc.Endpoint))
        {
            throw new ArgumentException("ICC endpoint not set.");
        }

        if (string.IsNullOrEmpty(settingsManager.Settings.Icc.Token))
        {
            throw new ArgumentException("ICC token not set.");
        }

        return GetClient(settingsManager.Settings.Icc.Endpoint,
            httpClientFactory.CreateClient(settingsManager.Settings.Icc.Token));
    }

    public IccExportApiClient GetClient(string baseUrl, HttpClient httpClient)
    {
        return new IccExportApiClient(baseUrl, httpClient)
        {
            ReadResponseAsString = true
        };
    }
}