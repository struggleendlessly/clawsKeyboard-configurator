using ckEditor2.Shared;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;

namespace ckEditorV3.Web.Components.Combo
{
    public partial class MultiplyPress : AuthenticatedAbstract, IDisposable
    {

        [Inject]
        StateContainer State { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }

        public int currentComboId = 0;
        protected override async Task OnInitializedAsync()
        {
            State.OnChange += StateHasChanged;
            await IsUserAuthenticated();
        }

        [Parameter]
        public ckEditor2.Shared.Models.UserSettingsModel.Page HighliteCombo { get; set; } = new();

        [Parameter]
        public EventCallback ExampleInstanceChanged { get; set; }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {

        }

        public override async Task SetParametersAsync(ParameterView parameters)
        {
            foreach (var prm in parameters)
            {

            }

            await base.SetParametersAsync(parameters);
        }
        protected override async Task OnParametersSetAsync()
        {
            
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void clickChooseCombo(int id)
        {
            currentComboId = id;
            State.DisplayMultiplyPressKeysSettings = StaticValues.displayInline;

            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object?>() {
                    { "isEdit", true },
                    { "edtitId", id }
                });

            stateComponentsRefs.MultiplyPressSettings.SetParametersAsync(paramToSet);
        }

        public void clickAddCombo()
        {
            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object?>() {
                    { "isNew", true }
                });
            stateComponentsRefs.MultiplyPressSettings.SetParametersAsync(paramToSet);

            State.DisplayMultiplyPressKeysSettings = StaticValues.displayInline;
        }

    }
}