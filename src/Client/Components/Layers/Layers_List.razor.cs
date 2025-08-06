using ckEditor2.Shared;
using ckEditor2.Shared.Models.UserSettingsModel;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Layers
{
    public partial class Layers_List: AuthenticatedAbstract, IDisposable
    {
        [Inject]
        ApiClient apiClient { get; set; }
        protected override async Task OnInitializedAsync()
        {
            State.OnChange += StateHasChanged;
            await IsUserAuthenticated();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {

        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void clickLayerCopyFrom()
        {
            State.DisplayLayersCopyFrom = StaticValues.displayInline;
        }

        public void clickLayerSettings(string val)
        {
            State.DisplayLayersSettings = StaticValues.displayInline;
        }

        public void clickSetCurrentLang(int val)
        {
            State.CurrentLanguage = val;
        }  
        
        public void clickSetCurrentLayer(int id)
        {
            State.CurrentLayer = id;
            State.DisplayLayersSettings = StaticValues.displayInline;
        }

        protected async Task clickNewLayerEmpty()
        {
            var newLayerId = 0;

            if (State.UserSettings.layer.Count > 0)
            {
                newLayerId = State.UserSettings.layer.Max(z => z.id) + 1;
            }

            State.
                UserSettings.           
                layer.           
                Update("new layer", newLayerId);

            State.CurrentLayer = newLayerId;
            await apiClient.PrivateSaveUserSettings();

            //await FillAvailableOptionsLayers();
        }
    }
}