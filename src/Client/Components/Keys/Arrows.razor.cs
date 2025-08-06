using ckEditor2.Shared;
using ckEditor2.Shared.ButtonConfigs;
using ckEditor2.Shared.Models.UserSettingsModel;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Keys
{
    public partial class Arrows : ComponentKeyGroupAbstract, IDisposable, ClickButtonInterface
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
        int y = 0;
        protected override void InitButtons()
        {
            var buttonsList = State.DisplayFunctionalArrows_Buttons;

            buttons = buttonsList;
        }

        public void clickButton(string id)
        {
            var buttonEnglishLang = buttons.Where(l => l.position.Equals(id, StringComparison.InvariantCultureIgnoreCase)).FirstOrDefault(new ckEditor2.Shared.Models.Button());

            var t =
                State.UserSettings.
                AddOrUpdate(
                    //"StateContainer.currentLayer.title",
                    State.CurrentLayer,
                    hidPageNumber,
                    $"{State.CurrentButton.c}_{State.CurrentButton.r}",
                    State.CurrentButton.side,
                    buttonEnglishLang.hidId);

            State.propertyUpdateAll = true;
            apiClient.PrivateSaveUserSettings();
        }

        public void clickButton(int displayedButtons)
        {
            throw new NotImplementedException();
        }
    }
}