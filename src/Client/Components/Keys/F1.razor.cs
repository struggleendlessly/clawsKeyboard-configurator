using ckEditor2.Shared;
using ckEditor2.Shared.ButtonConfigs;
using ckEditor2.Shared.Models.UserSettingsModel;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Keys
{
    public partial class F1 : ComponentKeyGroupAbstract, IDisposable, ClickButtonInterface
    {
        [Inject]
        ApiClient apiClient { get; set; }
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (State.prorertyName.Equals(nameof(State.CurrentLanguage)))
            {
                shouldRender = false;
                apiClient.SelectButtons();
                shouldRender = true;
                StateHasChanged();
            }

            InitButtons();

            if (firstRender)
            {

            }
        }

        protected override void InitButtons()
        {
            var buttonsList = State.DisplayFunctionalF1_Buttons;

            if (buttonsList.Count != 0)
            {
                x = 50;
                displayedButtons = 0;
                keyGroup = StaticValues.groupFunctionalF;

                buttons = buttonsList;
                param = ButtonConfigGroups.Get(keyGroup);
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