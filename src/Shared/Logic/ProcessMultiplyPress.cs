using ckEditor2.Shared.Models.UserSettingsHardwareModel;

using System.Text;
using System.Text.Json;

namespace ckEditor2.Shared.Logic
{
    public static class ProcessMultiplyPress
    {
        public static Dictionary<string, byte[]> Init(
            List<Models.UserSettingsModel.Layer> layers,
            int filesCount
            )
        {
            var model = new ProcessSettingsModel()
            {
                layers = layers,
                filesCount = filesCount
            };

            model.
                GetHardwareModels().
                GetFileContents();

            return model.Files;
        }

        static ProcessSettingsModel GetHardwareModels(this ProcessSettingsModel val)
        {
            var res = new UserSettingsMultiplyPressHardwareModel();

            foreach (var layer in val.layers)
            {
                foreach (var combo in layer.multiplyPress)
                {
                    var layerNum = (uint)layer.id;
                    var buttonTrigger = combo.ButtonTriggerHadware;
                    var buttonInstant = combo.ButtonInstantHardware;
                    var buttonResult = combo.ButtonResultHardware;
                    var numberOfClicks = (uint)combo.NumberOfClicks;
                    var showInstant = (uint)combo.ShowInstant;
                    var timeout = (uint)combo.TimeoutBetweenClicks;
                    var timePressIn = (uint)combo.TimePressIn;
                    var timePressOut = (uint)combo.TimePressOut;

                    res.manyclicks.AddRange(
                        new uint[]
                        {
                            layerNum ,
                            buttonTrigger,
                            buttonInstant,
                            buttonResult,
                            numberOfClicks,
                            showInstant,
                            timeout,
                            timePressIn,
                            timePressOut
                        });
                }
            }

            val.HardwareModel = res;

            return val;
        }

        static ProcessSettingsModel GetFileContents(this ProcessSettingsModel val)
        {
            var json = JsonSerializer.Serialize(val.HardwareModel);
            var tContent = Encoding.UTF8.GetBytes(json);
            var tName = $"Conf{val.filesCount.ToString("000")}";
            val.Files.Add(tName, tContent);

            return val;
        }

        class ProcessSettingsModel
        {
            public int filesCount { get; set; }
            public List<Models.UserSettingsModel.Layer> layers { get; set; }
            public UserSettingsMultiplyPressHardwareModel HardwareModel { get; set; } = new();
            public Dictionary<string, byte[]> Files { get; set; } = new Dictionary<string, byte[]>();
        }
    }
}
