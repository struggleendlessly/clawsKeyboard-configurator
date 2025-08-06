using ckEditor2.Shared;
using ckEditor2.Shared.Logic;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

using System.IO.Compression;
using System.Text.Json;
using System.Text;

using static System.Net.WebRequestMethods;
using ckEditor2.Shared.Models.UserSettingsHardwareModel;

namespace ckEditor2.Client.Components
{
    public partial class Downloads : IDisposable
    {
        [Inject]
        IJSRuntime JS { get; set; }

        [Inject]
        ApiClient apiClient { get; set; }

        [Inject]
        StaticProperties staticProperties { get; set; }
        //public Downloads(StaticProperties staticProperties)
        //{
        //    this.staticProperties = staticProperties;

        //}
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public async Task clickDownloadSettingsForKeyboard()
        {
            var files = new Dictionary<string, byte[]>();

            var jsonConf000 = JsonSerializer.Serialize(await Conf000());
            files.Add("Conf000", Encoding.UTF8.GetBytes(jsonConf000));

            var filesSettings = ProcessSettings.Init(
                State.UserSettings.layer,
                State.LinkingModel.links,
                State.hidModel.pages);

            foreach (var item in filesSettings)
            {
                files.Add(item.Key, item.Value);
            }

            var filesCombo = ProcessMultiplyPress.Init(
               State.UserSettings.layer,
               files.Count);

            foreach (var item in filesCombo)
            {
                files.Add(item.Key, item.Value);
            }

            var PinCode = staticProperties.initPinCode.value;

            var filesMacros = ProcessMacros.Init(
                State.hidModel.pages,
                State.UserSettings.macros,
                State.LanguagesModel.languages,
                staticProperties,
                State.UserSettings,
                staticProperties.initPinCode.value
                );

            var count = 0;

            foreach (var item in filesMacros)
            {
                files.Add($"{count}", item.Value);
                count++;
            }

            foreach (var item in await filesMacros.EncryptAsync(apiClient))
            {
                files.Add(item.Key, item.Value);
            }

            await Zip(files);
        }

        public async Task clickDownloadSettingsForBackup()
        {
            var json = JsonSerializer.Serialize(State.UserSettings);
            await DownloadInBrowser(json, "userSettingsBackup");
        }

        public async Task clickDownloadKeyboardOS()
        {
            var files = await apiClient.PublicDownloadKeyboardOS();

            await Zip(files, "KeyboardOS_", "");
        }

        public async Task clickDownloadKeyboardOSLoader()
        {
            var files = await apiClient.PublicDownloadKeyboardOSLoader();

            await Zip(files, "KeyboardOSLoader_", "");
        }

        async Task<UserSettingsConf000Model> Conf000()
        {
            var res = new UserSettingsConf000Model();

            //string[] ColorInitialArr = staticProperties.initColorInitial.value.Skip(1)
            //    .Zip(staticProperties.initColorInitial.value.Skip(2), (a, b) => $"{a}{b}")
            //    .ToArray();
            //string[] ColorPressedArr = staticProperties.initColorPressed.value.Skip(1)
            //    .Zip(staticProperties.initColorPressed.value.Skip(2), (a, b) => $"{a}{b}")
            //    .ToArray();
            //var t = Convert.ToInt32(ColorInitialArr[0], 16);

            //res.RGB_START = new int[] {
            //    Convert.ToInt32(ColorInitialArr[0], 16),
            //    Convert.ToInt32(ColorInitialArr[2], 16),
            //    Convert.ToInt32(ColorInitialArr[4], 16) };

            //res.RGB_PRESSED = new int[] {
            //    Convert.ToInt32(ColorPressedArr[0], 16),
            //    Convert.ToInt32(ColorPressedArr[2], 16),
            //    Convert.ToInt32(ColorPressedArr[4], 16) };

            res.numLayers = State.UserSettings.layer.Count();

            //res.WiFi_UID = staticProperties.initWiFiUID is null ? string.Empty : staticProperties.initWiFiUID.value;
            //res.WiFi_Password = staticProperties.initWifiPassword.value;
            res.TapDelay = Convert.ToInt32(staticProperties.initTapDelay.value);

            var response = await apiClient.PrivateMD5(staticProperties.initPinCode.value);

            if (response.IsSuccessStatusCode)
            {
                var result = (await response.Content.ReadAsStringAsync()).Replace("\"", "");
                res.PIN = result;
            }

            return res;
        }

        async Task Zip(
            Dictionary<string, byte[]> collection,
            string zipName = "clawsKeyboardConf_",
            string fileExtension = ".json")
        {
            //https://stackoverflow.com/questions/17232414/creating-a-zip-archive-in-memory-using-system-io-compression

            //string fileName = "export_" + DateTime.Now.ToString("yyyyMMddhhmmss") + ".xlsx";
            //byte[] fileBytes = here is your file in bytes
            byte[] compressedBytes;
            string fileNameZip = zipName + DateTime.Now.ToString("yyyyMMddhhmmss") + ".zip";

            using (var outStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(outStream, ZipArchiveMode.Create, true))
                {
                    foreach (var item in collection)
                    {
                        string fileName = item.Key + fileExtension;
                        byte[] fileBytes = item.Value;

                        var fileInArchive = archive.CreateEntry(fileName, CompressionLevel.Optimal);
                        using (var entryStream = fileInArchive.Open())
                        using (var fileToCompressStream = new MemoryStream(fileBytes))
                        {
                            fileToCompressStream.CopyTo(entryStream);
                        }
                    }
                }
                compressedBytes = outStream.ToArray();
            }

            await DownloadInBrowser(compressedBytes, fileNameZip);
        }

        private async Task<bool> DownloadInBrowser(byte[] json, string fileName)
        {

            var fileStream = new MemoryStream(json);

            using var streamRef = new DotNetStreamReference(stream: fileStream);

            await JS.InvokeVoidAsync(JSInvokeMethodList.downloadFileFromStream, fileName, streamRef);

            return true;
        }
        private async Task<bool> DownloadInBrowser(string json, string prefix)
        {

            var fileStream = new MemoryStream(Encoding.UTF8.GetBytes(json ?? ""));
            var fileName = "conf" + prefix + ".json";

            using var streamRef = new DotNetStreamReference(stream: fileStream);

            await JS.InvokeVoidAsync(JSInvokeMethodList.downloadFileFromStream, fileName, streamRef);

            return true;
        }
    }
}