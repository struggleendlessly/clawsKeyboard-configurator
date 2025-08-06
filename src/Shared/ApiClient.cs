using ckEditor2.Shared;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

using System.Net.Http;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text;
using System.Text.Json;

using static System.Net.Mime.MediaTypeNames;
using static System.Net.WebRequestMethods;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ckEditor2.Shared
{
    public class ApiClient
    {
        StateContainer State;
        IHttpClientFactory ClientFac;
        HttpClient _clientAnonymous;
        HttpClient _clientPrivate;

        public ApiClient(StateContainer state, IHttpClientFactory clientFac)
        {
            State = state;
            ClientFac = clientFac;
            _clientAnonymous = ClientFac.CreateClient("ckEditor2.ServerAPI.Anonymous");
            _clientPrivate = ClientFac.CreateClient("ckEditor2.ServerAPI.oauth");
        }

        public async Task GetPublicApi()
        {
            var hidModel = await _clientAnonymous.GetFromJsonAsync<string>("api/hid/keyboard");
            State.hidModel = JsonSerializer.Deserialize<HidModel>(hidModel);

            var lang = await _clientAnonymous.GetFromJsonAsync<string>("api/hid/languages");
            State.LanguagesModel = JsonSerializer.Deserialize<LanguagesModel>(lang);

            var macrosTypes = (await _clientAnonymous.GetFromJsonAsync<string>("api/hid/macrosTypes"));
            State.MacrosTypes = JsonSerializer.Deserialize<List<MacrosType>>(macrosTypes);

            var  linking = (await _clientAnonymous.GetFromJsonAsync<string>("api/hid/linking"));
            State.LinkingModel = JsonSerializer.Deserialize<LinkingModel>(linking);

            var generalSettingsTypes = await _clientAnonymous.GetFromJsonAsync<string>("api/hid/generalSettingsTypes");
            State.GeneralSettingsTypes = JsonSerializer.Deserialize<List<GeneralSettingsType>>(generalSettingsTypes);
        }

        public async Task PublicUserSettingsExample()
        {
            var userSettingsModel = await _clientAnonymous.GetFromJsonAsync<string>("api/hid/example");
            State.UserSettings = JsonSerializer.Deserialize<UserSettingsModel>(userSettingsModel);
        }

        public async Task<Dictionary<string, byte[]>> PublicDownloadKeyboardOS()
        {
            var res = await _clientAnonymous.GetFromJsonAsync<Dictionary<string, byte[]>>("api/hid/keyboardOs");

            return res;
        }  
        
        public async Task<Dictionary<string, byte[]>> PublicDownloadKeyboardOSLoader()
        {
            var res = await _clientAnonymous.GetFromJsonAsync<Dictionary<string, byte[]>>("api/hid/keyboardOs/loader");

            return res;
        }

        public class MailMessage
        {
            public string Subject;
            public string Sender;
            public DateTime ReceivedTime;
        }

        private string userDisplayName;
        private List<MailMessage> messages = new List<MailMessage>();

        public async Task GetPrivateApi()
        {
            //await PrivateUserPhoto();
            var userSettingsModel = await _clientPrivate.GetFromJsonAsync<string>("api/user");
            State.UserSettings = JsonSerializer.Deserialize<UserSettingsModel>(userSettingsModel);
        }

        public async Task PrivateUserPhoto()
        {

            var _httpClient = ClientFac.CreateClient("GraphAPI");

            try
            {
                var dataRequest = await _httpClient.GetAsync("https://graph.microsoft.com/beta/me");

                //if (dataRequest.IsSuccessStatusCode)
                //{

                //    var userData = System.Text.Json.JsonDocument.Parse(await dataRequest.Content.ReadAsStreamAsync());
                //    userDisplayName = userData.RootElement.GetProperty("displayName").GetString();
                //}

                var mailRequest = await _httpClient.GetAsync("https://graph.microsoft.com/v1.0/me/photo/$value");

                if (mailRequest.IsSuccessStatusCode)
                {
                    var fileBytes = await mailRequest.Content.ReadAsByteArrayAsync();

                    var ddd = System.Convert.ToBase64String(fileBytes);

                    await System.IO.File.WriteAllTextAsync(@"C:\Users\strug\Pictures\Saved Pictures\ttt.jpg", ddd);
                    await System.IO.File.WriteAllBytesAsync(@"C:\Users\strug\Pictures\Saved Pictures\ttt.jpg", fileBytes);

                    MemoryStream imageStream = new MemoryStream();
                    imageStream.Write(fileBytes, 0, fileBytes.Length);

                    // Include the file name along with extension (Eg: 'C:\TestImage.JPEG')
                    FileStream fs = System.IO.File.Create(@"D:\ttt.jpg");
                    imageStream.WriteTo(fs);

                    fs.Close();
                    imageStream.Close();


                }
            }
            catch (Exception ex)
            {
                // Tokens are not valid - redirect the user to log in again

            }
        }

        public async Task PrivateSaveUserSettings()
        {
            await _clientPrivate.PostAsJsonAsync("api/user", State.UserSettings);
        }

        public async Task<HttpResponseMessage> PrivateMD5(string v)
        {
            var t = Encoding.UTF8.GetBytes(v);
            var res = await _clientPrivate.PostAsJsonAsync("api/user/md5", t);

            return res;
        } 
        
        public async Task<HttpResponseMessage> PrivateEncrypt(Dictionary<string, byte[]> v)
        {
            var res = await _clientPrivate.PostAsJsonAsync("api/user/encrypt", v);

            return res;
        }

        public void SelectButtons()
        {
            SelectButtonsABC();
            SelectButtonsSymbols();
            SelectButtonsNumbers();
            SelectButtonsFunctional();
            SelectButtonsFunctionalF1();
            SelectButtonsFunctionalArrows();
            SelectButtonsMedia();
            SelectButtonsClaws();
            SelectButtonsClawsLayers();
        }

        Models.Page pageHidKeyboard07  => 
            State.
            hidModel.
            pages.
            Where(x=>x.hidPageNumber.Equals(StaticValues.hidPageNumberKeys)).
            Single();
        
        Models.Page pageHidKeyboardFF01 => 
            State.
            hidModel.
            pages.
            Where(x=>x.hidPageNumber.Equals(StaticValues.hidPageClawsKeys)).
            Single();
        Models.Page pageHidKeyboardFF04 => 
            State.
            hidModel.
            pages.
            Where(x=>x.hidPageNumber.Equals(StaticValues.hidPageClawsKeysLayers)).
            Single();

        public void SelectButtonsABC()
        {
            State.DisplayABC_Buttons = pageHidKeyboard07.buttons.
                SelectMany(button => button.languages, (button, lang) => new { button, lang }).
                Where(x => x.button.groupType.Equals(StaticValues.groupABC) || x.lang.groupType.Equals(StaticValues.groupABC)).
                Where(x => x.lang.languageId == State.CurrentLanguage).
                Select(x => x.button).
                ToList();
        }
        public void SelectButtonsSymbols()
        {
            State.DisplaySymbol_Buttons = pageHidKeyboard07.buttons.
                SelectMany(button => button.languages, (button, lang) => new { button, lang }).
                Where(x => x.button.groupType.Equals(StaticValues.groupSymbols) || x.lang.groupType.Equals(StaticValues.groupSymbols)).
                Where(x => x.lang.languageId == State.CurrentLanguage).
                Select(x => x.button).
                ToList();
        }
        public void SelectButtonsNumbers()
        {
            State.DisplayNumbers_Buttons = pageHidKeyboard07.buttons.
                 Where(x => x.groupType.Equals(StaticValues.groupNumbers)).
                 ToList();
        }

        public void SelectButtonsFunctional()
        {
            State.DisplayFunctional_Buttons = pageHidKeyboard07.buttons.
                 Where(x => x.groupType.Equals(StaticValues.groupFunctional)).
                 ToList();
        }

        public void SelectButtonsFunctionalArrows()
        {
            State.DisplayFunctionalArrows_Buttons = pageHidKeyboard07.buttons.
                 Where(x => x.groupType.Equals(StaticValues.groupFunctionalArrows)).
                 ToList();
        }

        public void SelectButtonsFunctionalF1()
        {
            State.DisplayFunctionalF1_Buttons = pageHidKeyboard07.buttons.
                 Where(x => x.groupType.Equals(StaticValues.groupFunctionalF)).
                 ToList();
        }

        public void SelectButtonsMedia()
        {
            State.DisplayMedia_Buttons = pageHidKeyboard07.buttons.
                 Where(x => x.groupType.Equals(StaticValues.groupMedia)).
                 ToList();
        }
        public void SelectButtonsClaws()
        {
            State.DisplayClawsKeys_Buttons = pageHidKeyboardFF01.buttons.ToList();
        }
        public void SelectButtonsClawsLayers()
        {
            State.DisplayClawsKeysLayers_Buttons = pageHidKeyboardFF04.buttons.ToList();
        }
        //protected async Task DownloadKeyboardOS()
        //{
        //    var files = await Http.GetFromJsonAsync<Dictionary<string, byte[]>>("HidData/KeyboardOS");

        //    await Zip(files, "KeyboardOS_", "");
        //}

        //protected async Task DownloadKeyboardOSLoader()
        //{
        //    var files = await Http.GetFromJsonAsync<Dictionary<string, byte[]>>("HidData/KeyboardOSLoader");

        //    await Zip(files, "KeyboardOSLoader_", "");
        //}
    }
}
