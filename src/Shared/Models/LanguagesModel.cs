namespace ckEditor2.Shared.Models
{
    public record LanguagesModel
    {
        public Language[] languages { get; set; } = new Language[0];
    }

    public record Language
    {
        public int id { get; set; }
        public string iso_name { get; set; }
        public string native_name { get; set; }
        public string iso_639_1 { get; set; }
    }
}
