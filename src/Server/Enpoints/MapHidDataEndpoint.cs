using ckEditor2.Shared.Logic;
using ckEditor2.Shared.Options;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ckEditor2.Server.Enpoints
{
    public static class MapHidDataEndpoint
    {

        public static RouteGroupBuilder MapHidEndpoints(this RouteGroupBuilder group)
        {
            group.MapGet("/keyboardOs", HidModel.KeyboardOSAsync);
            group.MapGet("/keyboardOs/loader", HidModel.KeyboardOSLoaderAsync);
            group.MapGet("/example", HidModel.GetExample);
            group.MapGet("/keyboard", HidModel.GetHidData);
            group.MapGet("/linking", HidModel.GetLinking);
            group.MapGet("/languages", HidModel.GetLanguages);
            group.MapGet("/macrosTypes", HidModel.GetMacrosTypes);
            group.MapGet("/generalSettingsTypes", HidModel.GetGeneralSettingsTypes);

            return group;
        }
    }

    public static class HidModel
    {
        static List<string> firmwareFiles;

        static HidModel()
        {
            firmwareFiles = [".bin", ".hash.txt", ".version.txt"];
        }

        public static IResult GetHidData(HttpRequest request)
        {
            string jsonString = File.ReadAllText(@"./data/Hid_KeyboardButtons.json");
            return Results.Ok(jsonString);
        }

        public static IResult GetLanguages(HttpRequest request)
        {
            string jsonString = File.ReadAllText(@"./data/Languages.json");
            return Results.Ok(jsonString);
        }

        public static IResult GetGeneralSettingsTypes(HttpRequest request)
        {
            string jsonString = File.ReadAllText(@"./data/GeneralSettings_types.json");
            return Results.Ok(jsonString);
        }
        public static IResult GetMacrosTypes(HttpRequest request)
        {
            string jsonString = File.ReadAllText(@"./data/Macros_types.json");
            return Results.Ok(jsonString);
        }
        public static IResult GetLinking(HttpRequest request)
        {
            string jsonString = File.ReadAllText(@"./data/Linking.json");
            return Results.Ok(jsonString);
        }

        public static async Task<IResult> GetExample(HttpRequest request)
        {
            var jsonString = File.ReadAllText(@"./data/User_settings_exmple.json");

            return Results.Ok(jsonString);
        }

        [HttpGet]
        public static async Task<IResult> KeyboardOSAsync(
            IOptions<AzureBlobKeyboardOS> optionsKeyboardOS)
        {
            var res = new Dictionary<string, byte[]>();

            var blob = new AzureBlob(optionsKeyboardOS.Value);

            foreach (var item in firmwareFiles)
            {
                var tFileName = $"latest/keyboardOS/{optionsKeyboardOS.Value.BlobNameKeyboardOs}{item}";
                var t = await blob.ReadBlobBytes(tFileName);
                res.Add(tFileName, t);
            }

            return Results.Ok(res);
        }

        [HttpGet]
        public static async Task<IResult> KeyboardOSLoaderAsync(
            IOptions<AzureBlobKeyboardOS> optionsKeyboardOS)
        {
            var res = new Dictionary<string, byte[]>();

            var blob = new AzureBlob(optionsKeyboardOS.Value);

            foreach (var item in firmwareFiles)
            {
                var tFileName = $"latest/loader/{optionsKeyboardOS.Value.BlobNameKeyboardOsLoader}{item}";
                var t = await blob.ReadBlobBytes(tFileName);
                res.Add(tFileName, t);
            }

            return Results.Ok(res);
        }
    }
}
