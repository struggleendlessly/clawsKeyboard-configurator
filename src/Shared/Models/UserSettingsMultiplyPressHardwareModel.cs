namespace ckEditor2.Shared.Models.UserSettingsHardwareModel
{
    public record UserSettingsMultiplyPressHardwareModel
    {
        public List<uint> manyclicks { get; set; } = new();
    }
}