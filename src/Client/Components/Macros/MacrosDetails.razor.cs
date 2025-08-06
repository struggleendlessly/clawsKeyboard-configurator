using ckEditor2.Shared;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Macros
{
    public partial class MacrosDetails : AuthenticatedAbstract, IDisposable
    {
        [Inject]
        ApiClient apiClient { get; set; }

        [Inject]
        StaticProperties staticProperties { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }

        ckEditor2.Shared.Models.UserSettingsModel.Macros tempModel = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
        string macroBody = string.Empty;
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await IsUserAuthenticated();

            if (firstRender)
            {

            }

            if (tempModel?.id != State.CurrentMacrosId && State.CurrentMacrosId != 0)
            {
                macroBody = string.Empty;
                tempModel = State?.UserSettings?.macros?.Where(z => z.id.Equals(State.CurrentMacrosId))?.FirstOrDefault();

                foreach (var item in tempModel.macrosBody)
                {
                    if (item.type.Equals(staticProperties.macroTypeText))
                    {
                        macroBody+=item.value;
                    }
                }


                StateHasChanged();
            }
            else
            {
                tempModel = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
            }
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void clickSetCurrentLang(int val)
        {
            State.CurrentLanguage = val;
        }

        public async void clickDeleteMacro()
        {
            State.UserSettings.macros.RemoveAll(z => z.id.Equals(State.CurrentMacrosId));
            clean();
            await apiClient.PrivateSaveUserSettings();
            State.DisplayMacrosDetails = StaticValues.displayNone;
        }

        private void clickEditAsText()
        {
            State.DisplayMacrosText = StaticValues.displayInline;
            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object>() { { "isEdit", true } });
            stateComponentsRefs.MacrosText.SetParametersAsync(paramToSet);

            tempModel = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
            State.DisplayMacrosDetails = StaticValues.displayNone;
        }

        private void clean()
        {
            macroBody = string.Empty;
            tempModel = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
            State.CurrentMacrosId = 0;
        }
        private void clickEditAsKeys()
        {
            State.DisplayMacrosKey = StaticValues.displayInline;
            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object>() { { "isEdit", true } });
            stateComponentsRefs.MacrosKey.SetParametersAsync(paramToSet);

            tempModel = new ckEditor2.Shared.Models.UserSettingsModel.Macros();
            State.DisplayMacrosDetails = StaticValues.displayNone;
        }
    }
}