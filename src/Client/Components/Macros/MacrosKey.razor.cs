using ckEditor2.Shared;
using ckEditor2.Shared.Logic;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.Models;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

using System.Text.Json;

namespace ckEditor2.Client.Components.Macros
{
    public partial class MacrosKey
    {
        [Inject]
        StaticProperties staticProperties { get; set; }

        [Inject]
        ApiClient apiClient { get; set; }

        [Parameter]
        public bool isEdit { get; set; }

        string displayRecord = StaticValues.displayInline;
        string displayStop = StaticValues.displayNone;
        string displayPause = StaticValues.displayNone;

        public TempMacroKeyModel tempModel = new TempMacroKeyModel();
        private InputText macroInputTextRef;
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
            tempModel = new TempMacroKeyModel(staticProperties);
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        protected override async Task OnParametersSetAsync()
        {
            if (isEdit)
            {
                var t = State.UserSettings.macros.Where(z => z.id.Equals(State.CurrentMacrosId)).Single();
                tempModel.generalMacros = t;
            }
            else
            {
                tempModel.generalMacros = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
            }
        }
        public void clickCancel()
        {
            State.DisplayMacrosKey = StaticValues.displayNone;
        }

        public async void clickSave()
        {
            var id = (State.UserSettings.macros.Max(z => z.id as int?) ?? default) + 1;
            var lang = State.LanguagesModel.languages.Where(z => z.id == tempModel.generalMacrosLanguage).SingleOrDefault(new Language() { id = 1 });

            if (!isEdit)
            {
                tempModel.generalMacros.id = id;
                tempModel.generalMacros.button.hidId = 10000 + id;
                tempModel.generalMacros.button.hidCode = id.ToString();
            }
            tempModel.generalMacros.language = lang;

            var jsonString = JsonSerializer.Serialize(tempModel.generalMacros);
            var macros = JsonSerializer.Deserialize<ckEditor2.Shared.Models.UserSettingsModel.Macros>(jsonString);

            var isSaved = SaveData(macros);

            if (isSaved)
            {
                await apiClient.PrivateSaveUserSettings();

                CleanTempMacroModel();
                State.DisplayMacrosKey = StaticValues.displayNone;
                StateHasChanged();
            }
        }

        void CleanTempMacroModel()
        {
            State.hidModel.pages.RemoveAll(z => z.hidPageNumber.Equals(StaticValues.hidPageNumberMacros, StringComparison.OrdinalIgnoreCase));
            State.hidModel.pages.Add(Calculations.MacrosToPage(State.UserSettings.macros));

            tempModel.value = string.Empty;
            tempModel.generalMacros = new ckEditor2.Shared.Models.UserSettingsModel.Macros() { macrosBody = new List<MacrosBody>() };
            tempModel.jeneralMacrosValue = string.Empty;
            tempModel.Init();
            tempModel.stopwatch.Stop();
            tempModel.generalMacros.forceLanguageChange = false;
        }
        public void onfocusout()
        {
            if (tempModel.isRecord)
            {
                tempModel.isPause = true;
                tempModel.isRecord = false;

                displayRecord = StaticValues.displayInline;
                displayPause = StaticValues.displayNone;
            }
        }
        public void clickRecord()
        {
            tempModel.isRecord = true;

            displayRecord = StaticValues.displayNone;
            displayStop = StaticValues.displayInline;
            displayPause = StaticValues.displayInline;

            macroInputTextRef.Element.Value.FocusAsync();

        }
        public void clickStop()
        {
            tempModel.isRecord = false;

            displayRecord = StaticValues.displayInline;
            displayStop = StaticValues.displayNone;
            displayPause = StaticValues.displayNone;
        }
        public void clickPause()
        {
            tempModel.isPause = true;
            tempModel.isRecord = false;

            displayRecord = StaticValues.displayInline;
            displayPause = StaticValues.displayNone;
        } 
        
        public void clickClean()
        {
            CleanTempMacroModel();

            tempModel.isPause = false;
            tempModel.isRecord = false;

            displayRecord = StaticValues.displayInline;
            displayStop = StaticValues.displayNone;
            displayPause = StaticValues.displayNone;
        }

        private bool SaveData(ckEditor2.Shared.Models.UserSettingsModel.Macros macros)
        {
            var res = false;

            if (isEdit)
            {
                var macroToUpdate = State.UserSettings.macros.Where(z => z.id.Equals(State.CurrentMacrosId)).Single();
                macroToUpdate = macros;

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