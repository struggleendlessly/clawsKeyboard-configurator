using ckEditor2.Shared;
using ckEditor2.Shared.Logic;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

using System.Text.Json;

namespace ckEditor2.Client.Components.Macros
{
    public partial class MacrosText
    {
        [Inject]
        StaticProperties staticProperties { get; set; }

        [Inject]
        ApiClient apiClient { get; set; }

        string macrosText = string.Empty;

        [Parameter]
        public bool isEdit { get; set; }
        public TempMacroTextModel tempModel { get; set; } = new();

        protected override void OnInitialized()
        {
            tempModel = new TempMacroTextModel(staticProperties);
            State.OnChange += StateHasChanged;
        }

        protected override async Task OnParametersSetAsync()
        {
            if (isEdit)
            {
                var t = State.UserSettings.macros.Where(z => z.id.Equals(State.CurrentMacrosId)).Single();
                tempModel.textMacros = t;
            }
        }


        public async void clickSave()
        {
            var id = (State.UserSettings.macros.Max(z => z.id as int?) ?? default) + 1;
            var lang = State.LanguagesModel.languages.Where(z => z.id == tempModel.textMacrosLanguage).SingleOrDefault(new Language() { id = 1 });

            tempModel.textMacros.macrosBody.Single().type = staticProperties.macroTypeText;

            if (!isEdit)
            {
                tempModel.textMacros.id = id;
                tempModel.textMacros.button.hidId = 10000 + id;
                tempModel.textMacros.button.hidCode = id.ToString();
            }

            tempModel.textMacros.language = lang;

            var jsonString = JsonSerializer.Serialize(tempModel.textMacros);
            var macros = JsonSerializer.Deserialize<ckEditor2.Shared.Models.UserSettingsModel.Macros>(jsonString);

            var isSaved = SaveData(macros);

            if (isSaved)
            {
                await apiClient.PrivateSaveUserSettings();

                CleanTempMacroModel();
                State.DisplayMacrosText = StaticValues.displayNone;
                StateHasChanged();
            }
        }

        void CleanTempMacroModel()
        {
            State.hidModel.pages.RemoveAll(z => z.hidPageNumber.Equals(StaticValues.hidPageNumberMacros, StringComparison.OrdinalIgnoreCase));
            State.hidModel.pages.Add(Calculations.MacrosToPage(State.UserSettings.macros));

            tempModel.textMacros = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
            tempModel.textMacros.macrosBody = new List<MacrosBody>() { new MacrosBody() };
            tempModel.textMacros.button = new ckEditor2.Shared.Models.Button();
            tempModel.textMacros.forceLanguageChange = false;
        }
        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }
        public void clickCancel()
        {
            State.DisplayMacrosText = StaticValues.displayNone;
        }
        private bool SaveData(ckEditor2.Shared.Models.UserSettingsModel.Macros macros)
        {
            var res = false;

            if (isEdit)
            {
                var macroToUpdate = State.UserSettings.macros.Where(z => z.id.Equals(State.CurrentMacrosId)).Single();
                var json = JsonSerializer.Serialize(tempModel.textMacros);

                macroToUpdate = JsonSerializer.Deserialize<ckEditor2.Shared.Models.UserSettingsModel.Macros>(json);
                

                State.DisplayMacrosDetails = StaticValues.displayNone;
                State.CurrentMacrosId = 0;
                res = true;
                isEdit = false;
            }
            else
            {
                State.UserSettings.macros.Add(macros);
                res = true;
            }


            return res;
        }
    }
}