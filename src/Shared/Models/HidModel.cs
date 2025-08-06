using System.ComponentModel.DataAnnotations;

namespace ckEditor2.Shared.Models
{
    public record HidModel
    {
        public List<Page> pages { get; set; } = new List<Page>();
    }

    public record Page
    {
        public string hidPageNumber { get; set; } = string.Empty;
        public string title { get; set; } = string.Empty;
        public List<Button> buttons { get; set; } = new List<Button>();
    }

    public record Button
    {
        [Required]
        [StringLength(int.MaxValue, MinimumLength = 1, ErrorMessage = "Name is too long.")]
        public string titleShort { get; set; } = string.Empty;
        [Required]
        [StringLength(int.MaxValue, MinimumLength = 1, ErrorMessage = "Name is too long.")]
        public string titleLong { get; set; } = string.Empty;
        public int hidId { get; set; }
        public string hidCode { get; set; } = string.Empty;
        public string linuxKeyCodeName { get; set; } = string.Empty;
        public string groupType { get; set; } = string.Empty;
        public string position { get; set; } = string.Empty;

        public List<LanguageValues> languages { get; set; } = new List<LanguageValues>();
    }

    public record LanguageValues
    {
        public int languageId { get; set; } = 1;
        public int order { get; set; } = 0;
        public string valueOriginal { get; set; } = string.Empty;
        public string valueModified { get; set; } = string.Empty;
        public string groupType { get; set; } = string.Empty;
    }


    public static class HidModelExtensions
    {
        public static LanguageValues Find(
            this HidModel val,
            string hidPageNumber,
            int hidId,
            int languageId)
        {
            var res = new LanguageValues();

            var button =
                val.
                pages.
                Where(z => string.Equals(z.hidPageNumber, hidPageNumber, StringComparison.CurrentCultureIgnoreCase))?.
                SingleOrDefault()?.
                buttons.
                Where(z => z.hidId == hidId).
                SingleOrDefault(new Button() { titleShort = string.Empty });

            var t = button?.languages?.Where(z => z.languageId == languageId)?.SingleOrDefault();

            if (t != null && !string.IsNullOrEmpty(t.valueOriginal))
            {
                res = t;
            }
            else
            {
                res.valueOriginal = button.titleShort;
                res.valueModified = button.titleLong;
            }

            return res;
        }
    }
}
