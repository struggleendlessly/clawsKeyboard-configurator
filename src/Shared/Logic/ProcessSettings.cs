using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsHardwareModel;

using System.Text;
using System.Text.Json;

namespace ckEditor2.Shared.Logic
{
    public static class ProcessSettings
    {
        public static Dictionary<string, byte[]> Init(
            List<Models.UserSettingsModel.Layer> layers,
            List<Link> links,
            List<Page> pages)
        {
            var model = new ProcessSettingsModel() { LayersExternal = layers, links = links, pages = pages };

            model.
                GetMaps().
                GetCodesForMatrix(Side.Left).
                GetCodesForMatrix(Side.Right).
                GetHardwareModels().
                GetFileContents();

            return model.Files;
        }

        static ProcessSettingsModel GetMaps(this ProcessSettingsModel val)
        {
            var res = new List<(Models.UserSettingsModel.Layer layer, List<uint> map)>();

            foreach (var layer in val.LayersExternal.OrderBy(z => z.id))
            {
                var flatHids =
                        layer.
                        page.
                        SelectMany(
                                    z => z.buttons.
                                    Select(x => new HidFlat()
                                    {
                                        matrixHalf = x.matrixHalf,
                                        matrixId = x.matrixId,
                                        hardwareValue = Calculations.CaculateHardwareValue(
                                            val.pages,
                                            z.hidPageNumber,
                                            x.hidId)
                                    })).
                       ToList();

                var t = new Layer()
                {
                    LayerExternal = layer,
                    flatHids = flatHids
                };

                val.LayersInternalWithFlatHids.Add(t);
            }

            return val;
        }

        static ProcessSettingsModel GetCodesForMatrix(this ProcessSettingsModel val, Side side)
        {
            foreach (var layersInternal in val.LayersInternalWithFlatHids)
            {
                var res = new Layer()
                {
                    LayerExternal = layersInternal.LayerExternal,
                    side = side
                };

                foreach (var item in val.links.Select((value, i) => new { i, value }))
                {
                    var link = item.value;
                    var index = item.i;

                    var list = layersInternal.flatHids.Where(z => string.Equals(z.matrixId, link.matrixIdSettings)).ToList();

                    var t = list.Where(z => z.matrixHalf.Contains(side.value, StringComparison.CurrentCultureIgnoreCase)).SingleOrDefault()?.hardwareValue;

                    if (t is null)
                    {
                        t = 458752;
                    }

                    res.codes.Add(Convert.ToUInt32(t));
                }

                val.LayersInternalWithCodes.Add(res);
            }

            return val;
        }

        static ProcessSettingsModel GetHardwareModels(this ProcessSettingsModel val)
        {
            foreach (var item in val.LayersInternalWithCodes.Select((value, i) => new { i, value }))
            {
                var layerExternal = item.value.LayerExternal;
                var side = item.value.side;
                var codes = item.value.codes;
                var index = item.i;

                var res = new UserSettingsHardwareModel();
                var mapLeftChunked = codes.Chunk(60).ToList();

                var layerHardwareLeft = new Models.UserSettingsHardwareModel.Layer();
                layerHardwareLeft.keymap = mapLeftChunked[0].ToList();
                layerHardwareLeft.encmap = mapLeftChunked[1].ToList();
                layerHardwareLeft.side = side.id;
                layerHardwareLeft.num = layerExternal.id;
                layerHardwareLeft.name = layerExternal.title;

                res.layer = layerHardwareLeft;

                val.HardwareModel.Add(res);
            }

            return val;
        }

        static ProcessSettingsModel GetFileContents(this ProcessSettingsModel val)
        {
            foreach (var item in val.HardwareModel.Select((value, i) => new { i, value }))
            {
                var HardwareModel = item.value;
                var index = item.i + 1;
                var res = new Dictionary<string, byte[]>();

                var json = JsonSerializer.Serialize(HardwareModel);
                var tContent = Encoding.UTF8.GetBytes(json);

                var tName = $"Conf{index.ToString("000")}";

                val.Files.Add(tName, tContent);
            }

            return val;
        }
    }
    class ProcessSettingsModel
    {
        public List<Models.UserSettingsModel.Layer> LayersExternal { get; set; }
        public List<Link> links { get; set; }
        public List<Page> pages { get; set; }

        public List<Layer> LayersInternalWithFlatHids { get; set; } = new List<Layer>();
        public List<Layer> LayersInternalWithCodes { get; set; } = new List<Layer>();
        public List<UserSettingsHardwareModel> HardwareModel { get; set; } = new List<UserSettingsHardwareModel>();
        public Dictionary<string, byte[]> Files { get; set; } = new Dictionary<string, byte[]>();
    }

    class Layer
    {
        public Models.UserSettingsModel.Layer LayerExternal { get; set; }
        public List<HidFlat> flatHids { get; set; } = new List<HidFlat>();
        public List<uint> codes { get; set; } = new List<uint>();
        public Side side { get; set; } = new Side();
    }

    class Side
    {
        public int id { get; set; }
        public string value { get; set; } = string.Empty;

        public static Side Left = new Side() { id = 0, value = "left" };
        public static Side Right = new Side() { id = 1, value = "right" };
    }

    class HidFlat
    {
        public string matrixHalf { get; set; } = string.Empty;
        public string matrixId { get; set; } = string.Empty;
        public uint hardwareValue { get; set; }
    }
}
