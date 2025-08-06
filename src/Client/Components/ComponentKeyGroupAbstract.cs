using ckEditor2.Shared;
using ckEditor2.Shared.ButtonConfigs;
using ckEditor2.Shared.Models;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace ckEditor2.Client.Components
{
    public abstract class ComponentKeyGroupAbstract : AuthenticatedAbstract
    {
        [Inject]
        protected StateContainer State { get; set; }

        protected RenderSingleSvgButton child;
        protected int x1 { get; set; } = 100;
        protected int k { get; set; } = 10;

        protected List<Button> buttons = new List<Button>();

        protected string hidPageNumber = StaticValues.hidPageNumberKeys;
        protected int x = 50;
        protected string keyGroup = ""; 
        protected string stroke = "purple";
        protected MatrixConfig param = new MatrixConfig();
        protected int lengthRows = 0;
        protected int displayedButtons = 0;

        protected abstract void InitButtons();


        protected bool shouldRender = true;
        protected override bool ShouldRender() => shouldRender;
    }
}
