using System.IO;
using System.Net.Http;
using SvwsIccCompanion.Http;
using SvwsIccCompanion.Settings;

namespace SvwsIccCompanion.IccExport;

public class HttpClientFactory : IHttpClientFactory
{
    private readonly ISettingsManager settingsManager;

    public HttpClientFactory(ISettingsManager settingsManager)
    {
        this.settingsManager = settingsManager;
    }
    
    public HttpClient CreateClient(string apiToken)
    {
        var handler = new HttpClientHandler();

        if (settingsManager.Settings.Icc.IgnoreCertificateWarnings)
        {
            handler.ClientCertificateOptions = ClientCertificateOption.Manual;
            handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => { return true; };
        }

        var client = new HttpClient(handler);

        if (settingsManager.Settings.LogHttpRequests && !string.IsNullOrEmpty(settingsManager.Settings.LoggingDirectory) && Directory.Exists(settingsManager.Settings.LoggingDirectory))
        {
            client = new HttpClient(new LogRequestHandler(handler, settingsManager.Settings.LoggingDirectory));
        }
        
        client.DefaultRequestHeaders.Add("X-Token", apiToken);

        return client;
    }
}