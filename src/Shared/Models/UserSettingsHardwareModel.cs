namespace ckEditor2.Shared.Models.UserSettingsHardwareModel
{
    public record UserSettingsHardwareModel
    {
        public Layer layer { get; set; } = new Layer();
    }

    public record Layer
    {
        public int num { get; set; }
        public int side { get; set; }
        public string name { get; set; } = string.Empty;
        public List<uint> keymap { get; set; } = new List<uint>();
        public List<uint> encmap { get; set; } = new List<uint>();
        public int numEffRGB { get; set; } = 1;
    }
    public record UserSettingsConf000Model
    {
        public int numLayers { get; set; } = 0;
        public int numEffRGB { get; set; } = 1;

        public int TapDelay { get; set; }
        public string PIN { get; set; }
        public string WiFi_UID { get; set; }
        public string WiFi_Password { get; set; }
    }

    public static class UserSettingsHardwareModelExtensions
    {
        //public static UserSettingsModel AddOrUpdate(
        //    this UserSettingsModel val,
        //    string hidPageNumber,
        //    string matrixId,
        //    string matrixHalf,
        //    string hidId)
        //{
        //    if (!string.IsNullOrEmpty(matrixId) && !string.IsNullOrEmpty(matrixHalf))
        //    {
        //        var res =
        //            val.
        //            IsNullPage().
        //            AddOrUpdatePage(hidPageNumber).
        //            IsNullButtons().
        //            AddOrUpdateButtons(matrixId, matrixHalf, hidId);
        //    }

        //    return val;
        //}

    }
}
