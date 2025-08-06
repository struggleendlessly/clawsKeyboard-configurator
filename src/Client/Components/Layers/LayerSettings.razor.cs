using ckEditor2.Shared;
using ckEditor2.Shared.Models.UserSettingsModel;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Layers
{
    public partial class LayerSettings : IDisposable, DeleteInterface
    {
        [Inject]
        ApiClient apiClient { get; set; }

        Layer TempLayer = new Layer() { id = -1 };

        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
        }
        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }
        protected override async Task OnParametersSetAsync()
        {

        }
        public async Task clickSave()
        {
            await apiClient.PrivateSaveUserSettings();
        }        

        public async Task clickDelete()
        {
            State.
                UserSettings.
                layer.
                Delete(State.CurrentLayer);

            await apiClient.PrivateSaveUserSettings();
            State.DisplayLayersSettings = StaticValues.displayNone;
            //State.propertyUpdateAll = true;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (State.UserSettings.layer.Count > 0 && TempLayer.id != State.CurrentLayer)
            {
                TempLayer.title = State.UserSettings.layer.Where(x => x.id == State.CurrentLayer).First().title;
                TempLayer.id = State.CurrentLayer;
                StateHasChanged();
            }
        }

        public async Task clickUpdateLayerName()
        {
            State.
                UserSettings.
                layer.
                Update(TempLayer.title, TempLayer.id);
            
            State.propertyUpdateAll =  true;
            apiClient.PrivateSaveUserSettings();
            //StateContainer.userSettings.layer = StateContainer.userSettings.layer.OrderBy(z => z.id).ToList();
        }

    }
}