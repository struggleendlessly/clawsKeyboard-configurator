using ckEditor2.Shared;

using Microsoft.AspNetCore.Components;

namespace ckEditorV3.Web.Components.Keys
{
    public partial class ComboPress : IDisposable
    {
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void changeFunctional(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayFunctional = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }

        public void changeABC(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayABC = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }

    }
}