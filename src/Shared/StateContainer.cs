using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsHardwareModel;
using ckEditor2.Shared.Models.UserSettingsModel;

using System.Globalization;

using Button = ckEditor2.Shared.Models.Button;

namespace ckEditor2.Shared.v2
{
    public class StateContainer
    {
        public HidModel hidModel { get; set; } = new();
        public LanguagesModel LanguagesModel { get; set; } = new();

        //private LinkingModel linking1 = new LinkingModel();
        private List<MacrosType> macrosTypes = new();
        public List<MacrosType> MacrosTypes { get => macrosTypes; set { macrosTypes = value; NotifyStateChanged(); } }

        private UserSettingsModel userSettings = new();
        public UserSettingsModel UserSettings { get => userSettings; set { userSettings = value; NotifyStateChanged(); } }

        private LinkingModel linking = new();
        public LinkingModel LinkingModel { get => linking; set { linking = value; NotifyStateChanged(); } }
        private List<GeneralSettingsType> generalSettingsTypes = new List<GeneralSettingsType>();
        public List<GeneralSettingsType> GeneralSettingsTypes { get => generalSettingsTypes; set { generalSettingsTypes = value; NotifyStateChanged(); } }

        //private UserSettingsHardwareModel userSettingsHardwareModel1 = new UserSettingsHardwareModel();

        private (int, int, string, LanguageValues languageValues, Models.UserSettingsModel.Page page) currentButton = (0, 0, "", new(), new());
        public (int c, int r, string side, LanguageValues languageValues, Models.UserSettingsModel.Page page) CurrentButton { get => currentButton; set { currentButton = value; NotifyStateChanged(nameof(currentButton)); } }

        private int currentLanguage = 1;
        public int CurrentLanguage { get => currentLanguage; set { currentLanguage = value; NotifyStateChanged(nameof(CurrentLanguage)); } }

        private int currentLayer = 0;
        public int CurrentLayer { get => currentLayer; set { currentLayer = value; NotifyStateChanged(); } }

        private int currentMacrosId = 0;
        public int CurrentMacrosId { get => currentMacrosId; set { currentMacrosId = value; NotifyStateChanged(); } }


        private string displayLeftPart = StaticValues.displayInline;
        public string DisplayLeftPart { get => displayLeftPart; set { displayLeftPart = value; NotifyStateChanged(); } }

        private string displayRightPart = StaticValues.displayInline;
        public string DisplayRightPart { get => displayRightPart; set { displayRightPart = value; NotifyStateChanged(); } }

        private string displayLayersList = StaticValues.displayNone;
        public string DisplayLayersList { get => displayLayersList; set { displayLayersList = value; NotifyStateChanged(); } }

        private string displayLayersCopyFrom = StaticValues.displayNone;
        public string DisplayLayersCopyFrom { get => displayLayersCopyFrom; set { displayLayersCopyFrom = value; NotifyStateChanged(); } }

        private string displayLayersSettings = StaticValues.displayNone;
        public string DisplayLayersSettings { get => displayLayersSettings; set { displayLayersSettings = value; NotifyStateChanged(); } }

        private string displayGeneralSettings = StaticValues.displayNone;
        public string DisplayGeneralSettings { get => displayGeneralSettings; set { displayGeneralSettings = value; NotifyStateChanged(); } }

        private string displayMacros = StaticValues.displayNone;
        public string DisplayMacros { get => displayMacros; set { displayMacros = value; NotifyStateChanged(); } }

        private string displayDownloads = StaticValues.displayNone;
        public string DisplayDownloads { get => displayDownloads; set { displayDownloads = value; NotifyStateChanged(); } }

        private string displayMacrosText = StaticValues.displayNone;
        public string DisplayMacrosText { get => displayMacrosText; set { displayMacrosText = value; NotifyStateChanged(); } }

        private string displayMacrosKey = StaticValues.displayNone;
        public string DisplayMacrosKey { get => displayMacrosKey; set { displayMacrosKey = value; NotifyStateChanged(); } }

        private string displayMacrosDetails = StaticValues.displayNone;
        public string DisplayMacrosDetails { get => displayMacrosDetails; set { displayMacrosDetails = value; NotifyStateChanged(); } }

        private string displaySetKeys = StaticValues.displayNone;
        public string DisplaySetKeys { get => displaySetKeys; set { displaySetKeys = value; NotifyStateChanged(); } }


        private List<Button> displayABC_Buttons = new();
        public List<Button> DisplayABC_Buttons { get => displayABC_Buttons; set { displayABC_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displaySymbol_Buttons = new List<Button>();
        public List<Button> DisplaySymbol_Buttons { get => displaySymbol_Buttons; set { displaySymbol_Buttons = value; NotifyStateChanged(); } }

        private string displayNumbers = StaticValues.displayNone;
        public string DisplayNumbers { get => displayNumbers; set { displayNumbers = value; NotifyStateChanged(); } }

        private List<Button> displayNumbers_Buttons = new();
        public List<Button> DisplayNumbers_Buttons { get => displayNumbers_Buttons; set { displayNumbers_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displayFunctional_Buttons = new();
        public List<Button> DisplayFunctional_Buttons { get => displayFunctional_Buttons; set { displayFunctional_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displayFunctionalArrows_Buttons = new();
        public List<Button> DisplayFunctionalArrows_Buttons { get => displayFunctionalArrows_Buttons; set { displayFunctionalArrows_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displayFunctionalF1_Buttons = new();
        public List<Button> DisplayFunctionalF1_Buttons { get => displayFunctionalF1_Buttons; set { displayFunctionalF1_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displayClawsKeys_Buttons = new();
        public List<Button> DisplayClawsKeys_Buttons { get => displayClawsKeys_Buttons; set { displayClawsKeys_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displayClawsKeysLayers_Buttons = new();
        public List<Button> DisplayClawsKeysLayers_Buttons { get => displayClawsKeysLayers_Buttons; set { displayClawsKeysLayers_Buttons = value; NotifyStateChanged(); } }

        private List<Button> displayMedia_Buttons = new();
        public List<Button> DisplayMedia_Buttons { get => displayMedia_Buttons; set { displayMedia_Buttons = value; NotifyStateChanged(); } }



        private string displayFunctional = StaticValues.displayNone;
        public string DisplayFunctional { get => displayFunctional; set { displayFunctional = value; NotifyStateChanged(); } }

        private string displayABC = StaticValues.displayNone;
        public string DisplayABC { get => displayABC; set { displayABC = value; NotifyStateChanged(); } }

        private string displaySpecialSymbols = StaticValues.displayNone;
        public string DisplaySpecialSymbols { get => displaySpecialSymbols; set { displaySpecialSymbols = value; NotifyStateChanged(); } }

        private string displayF1 = StaticValues.displayNone;
        public string DisplayF1 { get => displayF1; set { displayF1 = value; NotifyStateChanged(); } }

        private string displayMediaKeys = StaticValues.displayNone;
        public string DisplayMediaKeys { get => displayMediaKeys; set { displayMediaKeys = value; NotifyStateChanged(); } }

        private string displayComboPressKeys = StaticValues.displayNone;
        public string DisplayComboPressKeys { get => displayComboPressKeys; set { displayComboPressKeys = value; NotifyStateChanged(); } }

        private string displayMultiplyPressKeys = StaticValues.displayNone;
        public string DisplayMultiplyPressKeys { get => displayMultiplyPressKeys; set { displayMultiplyPressKeys = value; NotifyStateChanged(); } }

        private bool isSetValueKeyForCombo;
        public bool IsSetValueKeyForCombo { get => isSetValueKeyForCombo; set { isSetValueKeyForCombo = value; NotifyStateChanged(); } }

        private string displayMultiplyPressKeysSettings = StaticValues.displayNone;
        public string DisplayMultiplyPressKeysSettings { get => displayMultiplyPressKeysSettings; set { displayMultiplyPressKeysSettings = value; NotifyStateChanged(); } }

        private string displayArrows = StaticValues.displayNone;
        public string DisplayArrows { get => displayArrows; set { displayArrows = value; NotifyStateChanged(); } }

        private string displayClawsKeys = StaticValues.displayNone;
        public string DisplayClawsKeys { get => displayClawsKeys; set { displayClawsKeys = value; NotifyStateChanged(); } }
        private string displayClawsKeysLayers = StaticValues.displayNone;
        public string DisplayClawsKeysLayers { get => displayClawsKeysLayers; set { displayClawsKeysLayers = value; NotifyStateChanged(); } }


        private bool propertyUpdateAll1;
        public bool propertyUpdateAll { get => propertyUpdateAll1; set { propertyUpdateAll1 = value; NotifyStateChanged(); } }
        public string prorertyName { get; set; } = "";
        public event Action? OnChange;
        private void NotifyStateChanged(string prorertyName = "")
        {
            this.prorertyName = prorertyName;
            OnChange?.Invoke();
        }

    }
}
