using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using SvwsIccImporter.Http;
using SvwsIccImporter.Service;
using SvwsIccImporter.Settings;

namespace SvwsIccImporter.SvwsClient
{
    public class HttpClientFactory : IHttpClientFactory
    {
        private readonly ISettingsManager settingsManager;
        
        public HttpClientFactory(ISettingsManager settingsManager)
        {   
            this.settingsManager = settingsManager;
        }


        public HttpClient CreateHttpClient(string username, string password, bool ignoreCertificateWarnings)
        {
            var client = new HttpClient();
            var handler = new HttpClientHandler();

            if (ignoreCertificateWarnings)
            {
                handler.ClientCertificateOptions = ClientCertificateOption.Manual;
                handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => { return true; };
            }

            client = new HttpClient(handler);

            if (settingsManager.Settings.LogHttpRequests && !string.IsNullOrEmpty(settingsManager.Settings.LoggingDirectory) && Directory.Exists(settingsManager.Settings.LoggingDirectory))
            {
                client = new HttpClient(new LogRequestHandler(handler, settingsManager.Settings.LoggingDirectory));
            }

            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}")));
            return client;
        }
    }
}
