using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Layers
{
    public partial class LayerLayouts
    {
        [Parameter]
        public string Display { get; set; } = "none";

        private int x1 { get; set; } = 100;
        private int k { get; set; } = 10;
    }
}