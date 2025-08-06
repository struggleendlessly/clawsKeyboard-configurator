using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

namespace ckEditor2.Shared
{
    public record StaticProperties(StateContainer state)
    {
        public GeneralSettingsType initTapDelayType
        {
            get
            {
                var res = state.GeneralSettingsTypes.Get(StaticValues.macrosTypeDelayTap);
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
                    res = state.UserSettings.generalSettings.Get(initTapDelayType);
                }
                return res;
            }
        }

        public GeneralSettingsType initWiFiUIDType
        {
            get
            {
                var res = state.GeneralSettingsTypes.Get(StaticValues.generalSettingsWiFi_UID);
                return res;
            }
        }

        public GeneralSettings initWiFiUID
        {
            get
            {
                GeneralSettings res = null;
                if (initWiFiUIDType != null)
                {
                    res = state.UserSettings.generalSettings.Get(initWiFiUIDType);
                }

                return res;
            }
        }

        public GeneralSettingsType initWifiPasswordType
        {
            get
            {
                var res = state.GeneralSettingsTypes.Get(StaticValues.generalSettingsWiFi_Password);
                return res;
            }
        }

        public GeneralSettings initWifiPassword
        {
            get
            {
                GeneralSettings res = null;
                if (initWifiPasswordType != null)
                {
                    res = state.UserSettings.generalSettings.Get(initWifiPasswordType);
                }

                return res;
            }
        }

        public GeneralSettingsType initPinCodeType
        {
            get
            {
                var res = state.GeneralSettingsTypes.Get(StaticValues.generalSettingsPIN_code);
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
                    res = state.UserSettings.generalSettings.Get(initPinCodeType);
                }

                return res;
            }
        }

        public GeneralSettingsType initColorInitialType
        {
            get
            {
                var res = state.GeneralSettingsTypes.Get(StaticValues.generalSettingsColorInitial);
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
                    res = state.UserSettings.generalSettings.Get(initColorInitialType);
                }

                return res;
            }
        }

        public GeneralSettingsType initColorPressedType
        {
            get
            {
                var res = state.GeneralSettingsTypes.Get(StaticValues.generalSettingsColorPressed);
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
                    res = state.UserSettings.generalSettings.Get(initColorPressedType);
                }

                return res;
            }
        }

        public MacrosType macroTypeText
        {
            get
            {
                var res = state.MacrosTypes.Get(StaticValues.macrosTypeText);
                return res;
            }
        }

        public MacrosType macroTypeTapDelay
        {
            get
            {
                var res = state.MacrosTypes.Get(StaticValues.macrosTypeDelayTap);
                return res;
            }
        }

        public MacrosType macroTypeTap
        {
            get
            {
                var res = state.MacrosTypes.Get(StaticValues.macrosTypeTap);
                return res;
            }
        }

        public MacrosType macroTypeRelease
        {
            get
            {
                var res = state.MacrosTypes.Get(StaticValues.macrosTypeRelease);
                return res;
            }
        }

        public MacrosType macroTypePress
        {
            get
            {
                var res = state.MacrosTypes.Get(StaticValues.macrosTypePress);
                return res;
            }
        }

        public MacrosType macroTypeDelay
        {
            get
            {
                var res = state.MacrosTypes.Get(StaticValues.macrosTypeDelay);
                return res;
            }
        }
    }
}
