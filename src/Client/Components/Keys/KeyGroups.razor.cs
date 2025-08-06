using ckEditor2.Shared;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components.Keys
{
    public partial class KeyGroups:IDisposable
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

        public void changeNumbres(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayNumbers = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }

        public void changeSpecialSymbols(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplaySpecialSymbols = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        } 
        
        public void changeF1(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayF1 = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }

        public void changeClawsKeys(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayClawsKeys = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }
        public void changeClawsLayers(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayClawsKeysLayers = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }
        public void changeMedia(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayMediaKeys = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }
        public void changeArrows(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayArrows = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }
    }
}