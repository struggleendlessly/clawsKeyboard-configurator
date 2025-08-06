using Microsoft.AspNetCore.Components;

namespace ckEditorV3.Web.Components.Modals
{
    public partial class ModalDelete
    {
        [Parameter]
        public string Question { get; set; }

        [Parameter]
        public DeleteInterface Parent { get; set; }
    }
}
