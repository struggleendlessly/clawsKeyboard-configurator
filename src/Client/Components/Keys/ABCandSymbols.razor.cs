using ckEditor2.Shared;
using ckEditor2.Shared.ButtonConfigs;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Keys
{
    public partial class ABCandSymbols : ComponentKeyGroupAbstract, IDisposable, ClickButtonInterface
    {
        [Inject]
        ApiClient apiClient { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }
        protected override async Task OnInitializedAsync()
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
            var buttonsList = State.DisplayABC_Buttons;

            if (buttonsList.Count != 0)
            {
                x = 50;
                displayedButtons = 0;
                keyGroup = StaticValues.groupABC;

                buttons =
                    buttonsList.
                    OrderBy(x => x.languages.Where(l => l.languageId == State.CurrentLanguage).First().order).
                    ToList();

                param = ButtonConfigGroups.Get(keyGroup);
                lengthRows = (int)Math.Ceiling(buttons.Count / (double)param.lengthColumns);
            }
        }

        public void clickButton(int displayedButtons)
        {

            if (State.IsSetValueKeyForCombo)
            {
                var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object?>() { 
                    { "isKeySet", true },
                    { "hidIdButtonTrigger", buttons[displayedButtons].hidId },
                    { "hidPageNumberButtonTrigger", hidPageNumber } 
                });

                stateComponentsRefs.MultiplyPressSettings.SetParametersAsync(paramToSet);
                StateHasChanged();
            }
            else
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
        }

        public void clickButton(string id)
        {
            throw new NotImplementedException();
        }
    }

}