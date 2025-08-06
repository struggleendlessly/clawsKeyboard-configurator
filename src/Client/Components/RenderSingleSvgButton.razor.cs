using ckEditor2.Client.Components.Keys;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;

using System.Reflection.Metadata;

namespace ckEditor2.Client.Components
{
    public partial class RenderSingleSvgButton
    {
        [Inject]
        protected StateContainer State { get; set; }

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


            if (firstRender)
            {

            }
        }
        [Parameter]
        public ClickButtonInterface Parent { get; set; }
        [Parameter]
        public RenderFragment? ChildContent { get; set; }

        [Parameter]
        public int width { get; set; }
        [Parameter]
        public int height { get; set; }
        [Parameter]
        public int lengthRows { get; set; }
        [Parameter]
        public int lengthColumns { get; set; }
        [Parameter]
        public int x { get; set; }
        [Parameter]
        public int k { get; set; }
        [Parameter]
        public int buttonsCount { get; set; }
        [Parameter]
        public int displayedButtons { get; set; }
        [Parameter]
        public string stroke { get; set; }
        [Parameter]
        public string keyGroup { get; set; }
        [Parameter]
        public bool useIdInClick { get; set; }

        public int c = 0;
        public int r = 0;

    }
}