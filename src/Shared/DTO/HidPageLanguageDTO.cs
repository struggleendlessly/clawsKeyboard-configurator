using ckEditor2.Shared.Models;

namespace ckEditor2.Shared.DTO
{
    public record HidPageLanguageDTO
    {
        public Button Button { get; set; } = new Button();
        public string HidPageNumber { get; set; } = string.Empty;
        public List<LanguageValues> Language { get; set; } = new List<LanguageValues>();
    }
}
