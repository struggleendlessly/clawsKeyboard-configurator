using Azure.Storage.Blobs.Models;

using ckEditor2.Shared;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

using System.Drawing;
using System.Security.Claims;

namespace ckEditor2.Client.Components
{
    public partial class SvgKeyboard : IDisposable
    {
        [Inject]
        AuthenticationStateProvider AuthenticationStateProvider { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }

        int x1 { get; set; } = 100;
        int k { get; set; } = 10;
        string id = "";
        int x = 50;
        int y = 50;
        string stroke = "purple";
        string side = "svgLeft";

        ClaimsPrincipal user;
        protected override async Task OnInitializedAsync()
        {

            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            user = authState.User;

            State.OnChange += StateHasChanged;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {

            }
        }

        public void clickButton(int c, int r, string side)
        {
            var val = FillButtonValue(side, c, r);
            State.CurrentButton = (c, r, side, val.Item1, val.Item2);
        }
        ckEditor2.Shared.Models.UserSettingsModel.Page checkedButtonForHighlightCombo = new();

        public async void clickShowMultiplyPress(ckEditor2.Shared.Models.UserSettingsModel.Page v)
        {
            var button = checkedButtonForHighlightCombo.buttons.FirstOrDefault(new ckEditor2.Shared.Models.UserSettingsModel.Button());
            var buttonToHighlight = v.buttons.First();

            if (button.matrixHalf == buttonToHighlight.matrixHalf &&
                button.hidId == buttonToHighlight.hidId &&
                button.matrixId == buttonToHighlight.matrixId)
            {
                checkedButtonForHighlightCombo = new();
            }
            else
            {
                checkedButtonForHighlightCombo = v;
            }

            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object?>() {
                    { "HighliteCombo", checkedButtonForHighlightCombo }
                });

            await stateComponentsRefs.MultiplyPress.SetParametersAsync(paramToSet);
            State.DisplayMultiplyPressKeys = StaticValues.displayInline;
        }

        public (LanguageValues LanguageValues, ckEditor2.Shared.Models.UserSettingsModel.Page Page, int multiplyPressCount, int comboPressCount) FillButtonValue(string side, int c, int r)
        {
            (LanguageValues, ckEditor2.Shared.Models.UserSettingsModel.Page, int, int) res = (new LanguageValues() { valueModified = "", valueOriginal = "None" }, new(), 0, 0);

            if (State.UserSettings.layer.Count == 0 || State.CurrentLayer < 0 || State.UserSettings.layer.Count == 0)
            {
                return res;
            }

            var layer = State.UserSettings.layer.Where(x => x.id == State.CurrentLayer).FirstOrDefault();

            foreach (var page in layer.page)
            {
                var multiplyPress = layer.multiplyPress.Where(x => x.ButtonTriggerVirtual.hidPageNumber == page.hidPageNumber).Select(x => x.ButtonTriggerVirtual.buttons);
                var button = page.buttons.Where(x => x.matrixHalf.Equals(side) && x.matrixId.Equals($"{c}_{r}")).FirstOrDefault();

                if (button is null)
                {
                    continue;
                }

                var hidId = button.hidId;
                var t = State.hidModel.Find(page.hidPageNumber, hidId, State.CurrentLanguage);

                var tPage = new ckEditor2.Shared.Models.UserSettingsModel.Page()
                {
                    hidPageNumber = page.hidPageNumber,
                    buttons = new() {
                          new ckEditor2.Shared.Models.UserSettingsModel.Button()
                          {
                              hidId = hidId,
                              matrixHalf = side,
                              matrixId = $"{c}_{r}"
                          }
                     }
                };

                var multiplyPressCount = multiplyPress.Where(x => x.Any(z => z.hidId == hidId && z.matrixId == button.matrixId && z.matrixHalf == button.matrixHalf)).Count();

                res = (t, tPage, multiplyPressCount, 0);

                if (button is not null)
                {
                    break;
                }
            }

            if (res.Item1.valueModified.Length > 4)
            {
                res.Item1.valueModified = string.Empty;
            }

            if (res.Item1.valueOriginal.Length > 5)
            {
                res.Item1.valueOriginal = res.Item1.valueOriginal.Substring(0, 5);
            }

            return res;
        }

        public string isPressedClass(int c, int r, string side)
        {
            var res = "";

            if (State.CurrentButton.c == c &&
                State.CurrentButton.r == r &&
                State.CurrentButton.side == side)
            {
                res = "svg_buttonActive";
            }

            return res;
        }
    }
}