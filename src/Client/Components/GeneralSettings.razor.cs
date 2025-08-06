using ckEditor2.Shared;

using Microsoft.AspNetCore.Components;

namespace ckEditor2.Client.Components
{
    public partial class GeneralSettings : IDisposable
    {
        bool isCheckedRight;
        bool isCheckedLeft;
        protected override void OnInitialized()
        {
            State.OnChange += StateHasChanged;

            isCheckedRight = State.DisplayRightPart == StaticValues.displayInline ? true : false;
            isCheckedLeft = State.DisplayLeftPart == StaticValues.displayInline ? true : false;
        }

        public void Dispose()
        {
            State.OnChange -= StateHasChanged;
        }

        public void changeRightPart(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayRightPart = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }

        public void changeLeftPart(ChangeEventArgs e)
        {
            var isChecked = false;
            bool.TryParse(e.Value.ToString(), out isChecked);

            State.DisplayLeftPart = isChecked ? StaticValues.displayInline : StaticValues.displayNone;
        }
    }
}