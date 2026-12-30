using Newtonsoft.Json;

namespace SvwsIccCompanion.Settings
{
    public class JsonSettings : ISettings
    {
        [JsonProperty("icc")]
        public IIccSettings Icc { get; } = new JsonIccSettings();

        [JsonProperty("svws")]
        public ISvwsSettings Svws { get; } = new JsonSvwsSettings();
        
        [JsonProperty("importer")]
        public IImporterSettings Importer { get; } = new JsonImporterSettings();

        [JsonProperty("log_http_requests")]
        public bool LogHttpRequests { get; set; } = false;

        [JsonProperty("logging_directory")]
        public string? LoggingDirectory { get; set; } = null;
    }
}
