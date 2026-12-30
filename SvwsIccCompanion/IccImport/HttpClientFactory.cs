using System.IO;
using System.Net.Http;
using SchulIT.IccImport;
using SvwsIccCompanion.Http;
using SvwsIccCompanion.Settings;

namespace SvwsIccCompanion.IccImport
{
    public class HttpClientFactory : IHttpClientFactory
    {
        private readonly ISettingsManager settingsManager;

        public HttpClientFactory(ISettingsManager settingsManager)
        {
            this.settingsManager = settingsManager;
        }

        public HttpClient GetClient()
        {
            var client = new HttpClient();
            var handler = new HttpClientHandler();

            if (settingsManager.Settings.Icc.IgnoreCertificateWarnings)
            {
                handler.ClientCertificateOptions = ClientCertificateOption.Manual;
                handler.ServerCertificateCustomValidationCallback = (_, _, _, _) => { return true; };
            }

            client = new HttpClient(handler);

            if (settingsManager.Settings.LogHttpRequests && !string.IsNullOrEmpty(settingsManager.Settings.LoggingDirectory) && Directory.Exists(settingsManager.Settings.LoggingDirectory))
            {
                client = new HttpClient(new LogRequestHandler(handler, settingsManager.Settings.LoggingDirectory));
            }

            return client;
        }
    }
}
