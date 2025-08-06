using ckEditor2.Shared;
using ckEditor2.Shared.Models.UserSettingsModel;

namespace ckEditor2.Client.Components.Macros
{
    public class TempMacroTextModel
    {
        StaticProperties staticProperties { get; set; }
        public TempMacroTextModel()
        {

        }
        public TempMacroTextModel(StaticProperties staticProperties)
        {
            this.staticProperties = staticProperties;

        }

        public bool Init()
        {
            var res = false;

            if (staticProperties.initTapDelay is not null &&
                !textMacros.tapDelay.ToString().Equals(staticProperties.initTapDelay?.value, StringComparison.OrdinalIgnoreCase))
            {
                textMacros.tapDelay = Convert.ToInt32(10);
                res = true;

            }

            return res;
        }

        public int textMacrosLanguage { get; set; } = 1;

        public ckEditor2.Shared.Models.UserSettingsModel.Macros textMacros { get; set; } = new () { macrosBody = new List<MacrosBody>() { new MacrosBody() }, tapDelay = 15 };
    }
}