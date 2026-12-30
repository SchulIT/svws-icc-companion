namespace SvwsIccCompanion.Settings
{
    public interface IIccSettings
    {
        public string? Endpoint { get; set; }

        public string? Token { get; set; }

        public bool IgnoreCertificateWarnings { get; set; }
    }
}
