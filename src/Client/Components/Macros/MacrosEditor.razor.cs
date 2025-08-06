using ckEditor2.Shared;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Macros
{
    public partial class MacrosEditor : AuthenticatedAbstract, IDisposable
    {

        [Inject]
        StaticProperties staticProperties { get; set; }

        [Inject]
        StateContainerComponentsRefs stateComponentsRefs { get; set; }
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
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }
        public void clickTextMacro()
        {
            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object>() { { "isEdit", false } });
            stateComponentsRefs.MacrosKey.SetParametersAsync(paramToSet);

            State.DisplayMacrosText = StaticValues.displayInline;
            State.DisplayMacrosKey = StaticValues.displayNone;
            State.DisplayMacrosDetails = StaticValues.displayNone;
            State.CurrentMacrosId = 0;
        }
        public void clickKeyMacro()
        {
            var paramToSet = ParameterView.FromDictionary(new Dictionary<string, object>() { { "isEdit", false } });
            stateComponentsRefs.MacrosKey.SetParametersAsync(paramToSet);

            State.DisplayMacrosKey = StaticValues.displayInline;
            State.DisplayMacrosText = StaticValues.displayNone;
            State.DisplayMacrosDetails = StaticValues.displayNone;
            State.CurrentMacrosId = 0;
        } 
        
        public void clickShowMacroDetails(int id)
        {
            State.CurrentMacrosId = id;
            State.DisplayMacrosDetails = StaticValues.displayInline;
            State.DisplayMacrosKey = StaticValues.displayNone;
            State.DisplayMacrosText = StaticValues.displayNone;


        }
    }
}