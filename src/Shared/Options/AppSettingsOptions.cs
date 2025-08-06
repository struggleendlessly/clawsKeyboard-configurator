namespace ckEditor2.Shared.Options
{
    public record AppSettingsOptions
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string ContainerNameUser { get; set; } = string.Empty;
        public string BlobNameUserSettings { get; set; } = string.Empty;
        public string BlobNameKeyboardOs { get; set; } = string.Empty;
        public string BlobNameKeyboardOsLoader { get; set; } = string.Empty;
    }
    public record AzureBlobUserSettings: AppSettingsOptions
    {
        public const string Position = "AzureBlobUserSettings";
    }
    public record AzureBlobKeyboardOS: AppSettingsOptions
    {
        public const string Position = "AzureBlobKeyboardOS";
    }
}
