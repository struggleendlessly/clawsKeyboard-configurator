using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsHardwareModel;
using ckEditor2.Shared.Models.UserSettingsModel;

namespace ckEditor2.Shared.DTO
{
    public class StateContainer
    {
        private Macros generalMacrosBuffer1;
        private string fillAvailableOptionsSearch = string.Empty;
        private string fillAvailableOptionsLast = string.Empty;
        private string currentButton_id1 = string.Empty;
        private string currentButton_half1 = string.Empty;
        private string currentButton_value1 = string.Empty;
        private int currentLanguage_id1 = 1;
        private int currentButton_hidId1 = 0;
        private string currentLayerTitle1 = string.Empty;
        private int currentLayerId1 = 0;
        private int currentPageId1 = 0;
        private bool currentPageUpdate1 = false;

        private Models.UserSettingsModel.Layer currentLayer1;
        private HidModel hidKeyboard1 = new HidModel();
        private LinkingModel linking1 = new LinkingModel();
        private LanguagesModel languages1 = new LanguagesModel();
        private List<MacrosType> macrosTypes1 = new List<MacrosType>();
        private UserSettingsModel userSettings1 = new UserSettingsModel();
        private List<GeneralSettingsType> generalSettingsTypes1 = new List<GeneralSettingsType>();
        private UserSettingsHardwareModel userSettingsHardwareModel1 = new UserSettingsHardwareModel();
        public void NotifyStateChanged() => OnChange?.Invoke();
        public string latestPropertyChanged { get; set; } = "init";

        public event Action? OnChange;
        public Macros generalMacrosBuffer { get => generalMacrosBuffer1; set { generalMacrosBuffer1 = value; NotifyStateChanged(); } }
        public string FillAvailableOptionsLast { get => fillAvailableOptionsLast; set { fillAvailableOptionsLast = value; NotifyStateChanged(); } }
        public string FillAvailableOptionsSearch { get => fillAvailableOptionsSearch; set { fillAvailableOptionsSearch = value; currentPageUpdate = true; NotifyStateChanged(); } }
        public string currentButton_id { get => currentButton_id1; set { currentButton_id1 = value; NotifyStateChanged(); } }
        public string currentButton_half { get => currentButton_half1; set { currentButton_half1 = value; NotifyStateChanged(); } }
        public string currentButton_value { get => currentButton_value1; set { currentButton_value1 = value; NotifyStateChanged(); } }
        public int currentButton_hidId { get => currentButton_hidId1; set { currentButton_hidId1 = value; NotifyStateChanged(); } }
        public Models.UserSettingsModel.Layer currentLayer { get => userSettings1.layer.Get(currentLayerId1); }
        public bool linkedLanguagesChanged { set { NotifyStateChanged(); } }
        public int currentLayerId { get => currentLayerId1; set { currentLayerId1 = value; NotifyStateChanged(); } }
        public int currentPageId { get => currentPageId1; set { currentPageId1 = value; NotifyStateChanged(); } }
        public bool currentPageUpdate { get => currentPageUpdate1; set { currentPageUpdate1 = value; NotifyStateChanged(); } }

        public LinkingModel linking { get => linking1; set { linking1 = value; NotifyStateChanged(); } }
        public HidModel hidKeyboard { get => hidKeyboard1; set { hidKeyboard1 = value; NotifyStateChanged(); } }
        public LanguagesModel languages { get => languages1; set { languages1 = value; NotifyStateChanged(); } }
        public int currentLanguage_id { get => currentLanguage_id1; set { currentLanguage_id1 = value; NotifyStateChanged(); } }
        public List<MacrosType> macrosTypes { get => macrosTypes1; set { macrosTypes1 = value; NotifyStateChanged(); } }
        public UserSettingsModel userSettings { get => userSettings1; set { userSettings1 = value; NotifyStateChanged(); } }
        public List<GeneralSettingsType> generalSettingsTypes { get => generalSettingsTypes1; set { generalSettingsTypes1 = value; NotifyStateChanged(); } }
        public UserSettingsHardwareModel userSettingsHardwareModel { get => userSettingsHardwareModel1; set { userSettingsHardwareModel1 = value; NotifyStateChanged(); } }
        ////////////////////////////////////////////////////////////////////////////////////
        public GeneralSettingsType initTapDelayType
        {
            get
            {
                var res = generalSettingsTypes.Get(StaticValues.macrosTypeDelayTap);
                return res;
            }
        }
        public GeneralSettings initTapDelay
        {
            get
            {
                GeneralSettings res = null;
                if (initTapDelayType != null)
                {
                    res = userSettings.generalSettings.Get(initTapDelayType);
                }
                return res;
            }
        }

        public GeneralSettingsType initWiFiUIDType
        {
            get
            {
                var res = generalSettingsTypes.Get(StaticValues.generalSettingsWiFi_UID);
                return res;
            }
        }

        public GeneralSettings initWiFiUID
        {
            get
            {
                GeneralSettings res = null;
                if (initTapDelayType != null)
                {
                    res = userSettings.generalSettings.Get(initWiFiUIDType);
                }

                return res;
            }
        }

        public GeneralSettingsType initWifiPasswordType
        {
            get
            {
                var res = generalSettingsTypes.Get(StaticValues.generalSettingsWiFi_Password);
                return res;
            }
        }

        public GeneralSettings initWifiPassword
        {
            get
            {
                GeneralSettings res = null;
                if (initTapDelayType != null)
                {
                    res = userSettings.generalSettings.Get(initWifiPasswordType);
                }

                return res;
            }
        }

        public GeneralSettingsType initPinCodeType
        {
            get
            {
                var res = generalSettingsTypes.Get(StaticValues.generalSettingsPIN_code);
                return res;
            }
        }

        public GeneralSettings initPinCode
        {
            get
            {
                GeneralSettings res = null;
                if (initTapDelayType != null)
                {
                    res = userSettings.generalSettings.Get(initPinCodeType);
                }

                return res;
            }
        }

        public GeneralSettingsType initColorInitialType
        {
            get
            {
                var res = generalSettingsTypes.Get(StaticValues.generalSettingsColorInitial);
                return res;
            }
        }

        public GeneralSettings initColorInitial
        {
            get
            {
                GeneralSettings res = null;
                if (initTapDelayType != null)
                {
                    res = userSettings.generalSettings.Get(initColorInitialType);
                }

                return res;
            }
        }

        public GeneralSettingsType initColorPressedType
        {
            get
            {
                var res = generalSettingsTypes.Get(StaticValues.generalSettingsColorPressed);
                return res;
            }
        }

        public GeneralSettings initColorPressed
        {
            get
            {
                GeneralSettings res = null;
                if (initTapDelayType != null)
                {
                    res = userSettings.generalSettings.Get(initColorPressedType);
                }

                return res;
            }
        }

        public MacrosType macroTypeText
        {
            get
            {
                var res = macrosTypes.Get(StaticValues.macrosTypeText);
                return res;
            }
        }

        public MacrosType macroTypeTapDelay
        {
            get
            {
                var res = macrosTypes.Get(StaticValues.macrosTypeDelayTap);
                return res;
            }
        }

        public MacrosType macroTypeTap
        {
            get
            {
                var res = macrosTypes.Get(StaticValues.macrosTypeTap);
                return res;
            }
        }

        public MacrosType macroTypeRelease
        {
            get
            {
                var res = macrosTypes.Get(StaticValues.macrosTypeRelease);
                return res;
            }
        }

        public MacrosType macroTypePress
        {
            get
            {
                var res = macrosTypes.Get(StaticValues.macrosTypePress);
                return res;
            }
        }

        public MacrosType macroTypeDelay
        {
            get
            {
                var res = macrosTypes.Get(StaticValues.macrosTypeDelay);
                return res;
            }
        }

    }
}
