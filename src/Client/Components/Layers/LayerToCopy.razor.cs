using ckEditor2.Shared;
using ckEditor2.Shared.Models.UserSettingsModel;

using Microsoft.AspNetCore.Components;

using System.Text.Json;

namespace ckEditor2.Client.Components.Layers
{
    public partial class LayerToCopy
    {
        [Inject]
        ApiClient apiClient { get; set; }
        int layerToCopy { get; set; } = -1;
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void clickSetToCopyLayer(int val)
        {
            layerToCopy = val;
        }
        public void clickCopyLayer()
        {
            if (layerToCopy == -1)
            {
                return;
            }

            var toCopy = State.UserSettings.layer.Where(x => x.id == layerToCopy).First();
            var jsonToCopy = JsonSerializer.Serialize(toCopy.page);
            var deserialized = JsonSerializer.Deserialize<List<Page>>(jsonToCopy);

            State.
                UserSettings.
                layer.
                Update(toCopy.title + "_Copy", State.UserSettings.layer.Max(z => z.id as int?) + 1 ?? default(int) + 1);

            State.UserSettings.layer.Last().page = deserialized;
            State.propertyUpdateAll = true;
            apiClient.PrivateSaveUserSettings();
        }

        public void clickCancel()
        {


        }
    }
}