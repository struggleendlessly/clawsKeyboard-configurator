using ckEditor2.Shared;
using ckEditor2.Shared.Models.UserSettingsModel;
using ckEditor2.Shared.v2;

using Microsoft.AspNetCore.Components.Web;

using System.Diagnostics;

namespace ckEditor2.Client.Components.Macros
{
    public class TempMacroKeyModel
    {
        public ckEditor2.Shared.Models.UserSettingsModel.Macros generalMacrosBuffer { get; set; }
        StaticProperties staticProperties { get; set; }
        public bool isRecord = false;
        public bool isPause = false;

        public int GeneralMacrosMaxId
        {
            get
            {
                var res = generalMacros.macrosBody?.Max(z => z.id as int?) + 1 ?? default(int) + 1;
                return res;
            }
        }

        public TempMacroKeyModel()
        {

        }
        public TempMacroKeyModel(StaticProperties staticProperties)
        {
            this.staticProperties = staticProperties;

        }

        public bool Init()
        {
            var res = false;

            //if (CurrentValues.initTapDelay is not null &&
            //    !generalMacros.tapDelay.ToString().Equals(CurrentValues.initTapDelay?.value, StringComparison.OrdinalIgnoreCase))
            //{
            //    generalMacros.tapDelay = Convert.ToInt32(CurrentValues.initTapDelay?.value);
            //    res = true;
            //}

            return res;
        }

        public Stopwatch stopwatch = new Stopwatch();
        public string value = string.Empty;
        public bool jeneralMacrosDelay { get; set; }
        public int generalMacrosAddType { get; set; } = 2;
        public string generalMacrosAddValue { get; set; } = string.Empty;
        public string jeneralMacrosValue { get; set; } = string.Empty;
        public bool generalMacrosAddBool { get; set; }
        public int generalMacrosLanguage { get; set; } = 1;
        public bool generalMacrosFixedDelay { get; set; } = true;
        public StateContainer CurrentValues { get; set; } = new StateContainer();

        public ckEditor2.Shared.Models.UserSettingsModel.Macros generalMacros { get; set; } = new () { macrosBody = new List<MacrosBody>(), tapDelay = 15 };


        public void cleanGeneralMacros()
        {
            generalMacros = new () { macrosBody = new List<MacrosBody>() };
            jeneralMacrosValue = string.Empty;
            //CurrentValues.generalMacrosBuffer = null;
            Init();
            stopwatch.Stop();
        }

        public void generalMacrosDelete(int id)
        {
            var t = generalMacros.macrosBody.Where(x => x.id == id).Single();
            generalMacros.macrosBody.Remove(t);
            //CurrentValues.generalMacrosBuffer = generalMacros;
            //base.StateHasChanged();
        }

        public void generalMacrosFixedDelayChangedAsync(EventArgs args)
        {
            //if (!generalMacrosFixedDelay)
            //{
            //    foreach (var item in generalMacros.macrosBody.Where(z => z.type.Equals(CurrentValues.macroTypeDelay)))
            //    {
            //        item.value = generalMacros.tapDelay.ToString();
            //    }

            //    //CurrentValues.latestPropertyChanged = string.Empty;
            //}
        }

        void GetDelay()
        {
            var delay = 0L;

            if (stopwatch.IsRunning)
            {
                delay = stopwatch.ElapsedMilliseconds;
                stopwatch.Restart();
            }
            else
            {
                stopwatch.Start();
            }

            if (generalMacrosFixedDelay)
            {
                delay = generalMacros.tapDelay;
            }

            var res = new MacrosBody()
            {
                id = GeneralMacrosMaxId,
                type = staticProperties.macroTypeDelay,
                value = delay.ToString()
            };

            generalMacros.macrosBody.Add(res);
        }

        public void onkeydown(KeyboardEventArgs e)
        {
            if (!isRecord)
            {
                return;
            }

            GetDelay();
            var res = new MacrosBody()
            {
                id = GeneralMacrosMaxId,
                type = staticProperties.macroTypePress,
                value = e.Key
            };

            generalMacros.macrosBody.Add(res);

        }
        public void onkeyup(KeyboardEventArgs e)
        {
            if (!isRecord)
            {
                return;
            }

            GetDelay();
            var res = new MacrosBody()
            {
                id = GeneralMacrosMaxId,
                type = staticProperties.macroTypeRelease,
                value = e.Key
            };

            generalMacros.macrosBody.Add(res);
        }
    }
}