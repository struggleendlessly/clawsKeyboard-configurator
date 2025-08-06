using ckEditor2.Shared.ButtonConfigs;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared;
using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Keys
{
    public partial class ClawsKeysLayers : ComponentKeyGroupAbstract, IDisposable, ClickButtonInterface
    {
        [Inject]
        ApiClient apiClient { get; set; }
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
            hidPageNumber = StaticValues.hidPageClawsKeysLayers;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            InitButtons();

            if (firstRender)
            {

            }
        }

        int y = 0;

        protected override void InitButtons()
        {
            var buttonsList = State.DisplayClawsKeysLayers_Buttons;

            if (buttonsList.Count != 0)
            {
                displayedButtons = 0;
                keyGroup = StaticValues.groupClawsLayers;

                buttons = buttonsList;
                param = ButtonConfigGroups.Get(keyGroup);
                x = param.width / 2;
                y = param.height / 2;
                lengthRows = param.lengthRows;
            }
        }

        public void clickButton(int displayedButtons)
        {
            var t =
                State.UserSettings.
                AddOrUpdate(
                    //"StateContainer.currentLayer.title",
                    State.CurrentLayer,
                    hidPageNumber,
                    $"{State.CurrentButton.c}_{State.CurrentButton.r}",
                    State.CurrentButton.side,
                    buttons[displayedButtons].hidId);

            State.propertyUpdateAll = true;
            apiClient.PrivateSaveUserSettings();
        }

        public void clickButton(string id)
        {
            throw new NotImplementedException();
        }
    }
}