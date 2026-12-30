namespace SvwsIccCompanion.Settings
{
    public interface ISettings
    {
        public IIccSettings Icc { get; }

        public ISvwsSettings Svws { get; }
        
        public IImporterSettings Importer { get; }

        public bool LogHttpRequests { get; set; }

        public string? LoggingDirectory { get; set; }
    }
}
