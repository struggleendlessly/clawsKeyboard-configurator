using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Modals
{
    public partial class ModalDelete
    {
        [Parameter]
        public string Question { get; set; }

        [Parameter]
        public DeleteInterface Parent { get; set; }
    }
}
