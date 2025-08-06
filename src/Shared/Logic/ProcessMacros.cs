using ckEditor2.Shared.Models;
using ckEditor2.Shared.Models.UserSettingsModel;

using System.Globalization;
using System.Text;

namespace ckEditor2.Shared.Logic
{
    public static class ProcessMacros
    {
        public static Dictionary<string, byte[]> Init(
            List<Models.Page> pages,
            List<Macros> macros,
            Language[] languages,
            StaticProperties staticProperties,
            UserSettingsModel userSettings,
            string PinCode
            )
        {
            var model = new ProcessMacrosModel()
            {
                MacrosExternal = macros,
                StaticProperties = staticProperties,
                Pages = pages,
                Languages = languages,
                PinCode = PinCode,
                UserSettings = userSettings
            };

            model.
                LanguageModifierProcess().
                SplitMacrosByType().
                ProcessMacroText().
                ProcessMacroGeneral();

            model.Files.Add("pinMd5", Encoding.UTF8.GetBytes(PinCode));

            return model.Files;
        }

        static ProcessMacrosModel SplitMacrosByType(this ProcessMacrosModel val)
        {
            foreach (var item in val.MacrosExternal)
            {
                if (item.macrosBody.Count() == 1 &&
                   item.macrosBody.FirstOrDefault() != null &&
                   item.macrosBody.First().type.id == val.StaticProperties.macroTypeText.id)
                {
                    val.MacrosText.Add(item);
                }
                else
                {
                    val.MacrosGeneral.Add(item);
                }
            }

            return val;
        }

        static ProcessMacrosModel ProcessMacroText(this ProcessMacrosModel val)
        {
            var modifierHidCode = (uint)225; //left shift
            var modifierDecCode = modifierHidCode + 7 * 65536;

            foreach (var item in val.MacrosText)
            {
                var t = new List<byte>();

                var hids =
                        val.
                        Pages.
                        Where(z => z.hidPageNumber.Equals(StaticValues.hidPageNumberKeys, StringComparison.OrdinalIgnoreCase)).
                        Single().
                        buttons.
                        SelectMany(
                            z => z.languages.Where(x => x.languageId == item.language.id),
                            (a, b) => new
                            {
                                Button = a,
                                Language = b
                            });

                var language = val.Languages.Where(x => x.id == item.language.id).Single();

                if (val.LinkedLanguages.Any(z => z.language.id == item.language.id) && item.forceLanguageChange)
                {
                    var macrosBodies = new List<MacrosBody>();
                    var linkedLanguage = val.LinkedLanguages.Where(z => z.language.id == item.language.id).Single();
                    macrosBodies.AddRange(linkedLanguage.macrosBody);
                    macrosBodies.AddRange(item.macrosBody);
                    t.AddRange(macrosBodies.MacroBodyToBytes(val));
                }

                var textMacro = item.macrosBody.First().value;

                var tapDelay = Calculations.MacroToBytes(val.StaticProperties.macroTypeTapDelay.id, (uint)item.tapDelay);
                t.AddRange(tapDelay);

                foreach (var macroChar in textMacro)
                {
                    Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(language.iso_639_1);

                    var hidId =
                            hids.
                            Where(z => z.Language.valueOriginal.Contains(macroChar, StringComparison.CurrentCulture) ||
                                  z.Language.valueModified.Contains(macroChar, StringComparison.CurrentCulture)).
                            FirstOrDefault();

                    if (hidId is not null &&
                        hidId.Language.valueOriginal.Contains(macroChar, StringComparison.CurrentCulture))
                    {
                        uint keyInt = Convert.ToUInt32(hidId.Button.hidCode, 16) + 7 * 65536;
                        var b = Calculations.MacroToBytes(val.StaticProperties.macroTypeTap.id, keyInt);
                        t.AddRange(b);
                    }

                    if (hidId is not null &&
                      hidId.Language.valueModified.Contains(macroChar, StringComparison.CurrentCulture))
                    {
                        var modifierPress = Calculations.MacroToBytes(val.StaticProperties.macroTypePress.id, modifierDecCode);
                        t.AddRange(modifierPress);

                        uint keyInt = Convert.ToUInt32(hidId.Button.hidCode, 16) + 7 * 65536;
                        var code = Calculations.MacroToBytes(val.StaticProperties.macroTypeTap.id, keyInt);
                        t.AddRange(code);

                        var modifierRelease = Calculations.MacroToBytes(val.StaticProperties.macroTypeRelease.id, modifierDecCode);
                        t.AddRange(modifierRelease);
                    }
                }

                val.Files.Add(item.button.hidCode, t.AddEnds());
            }

            return val;
        }

        static ProcessMacrosModel ProcessMacroGeneral(this ProcessMacrosModel val)
        {
            foreach (var item in val.MacrosGeneral)
            {
                var t = new List<byte>();
                var macrosBodies = new List<MacrosBody>();

                //var hids =
                //        val.
                //        Pages.
                //        SelectMany(
                //                z => z.buttons,
                //                (a, b) => new HidPageLanguageDTO()
                //                {
                //                    Button = b,
                //                    HidPageNumber = a.hidPageNumber,
                //                    Language = b.languages
                //                }).
                //        ToList();

                if (val.LinkedLanguages.Any(z => z.language.id == item.language.id) && item.forceLanguageChange)
                {
                    var linkedLanguage = val.LinkedLanguages.Where(z => z.language.id == item.language.id).Single();
                    macrosBodies.AddRange(linkedLanguage.macrosBody);
                    macrosBodies.AddRange(item.macrosBody);
                }
                else
                {
                    macrosBodies = item.macrosBody;
                }

                t.AddRange(macrosBodies.MacroBodyToBytes(val));

                //foreach (var macrosBody in macrosBodies)
                //{
                //    if (macrosBody.type.id == val.stateContainer.macroTypeDelay.id)
                //    {
                //        var delay = Calculations.MacroToBytes(val.stateContainer.macroTypeDelay.id, Convert.ToUInt32(macrosBody.value));
                //        t.AddRange(delay);
                //    }
                //    else
                //    {
                //        var hidId =
                //                hids.
                //                Where(z => z.Language.Any(x => x.valueOriginal.Contains(macrosBody.value, StringComparison.OrdinalIgnoreCase)) ||
                //                      z.Button.titleShort.Contains(macrosBody.value, StringComparison.OrdinalIgnoreCase)).
                //                FirstOrDefault();

                //        if (hidId is not null)
                //        {
                //            uint keyInt = Convert.ToUInt32(hidId.Button.hidCode, 16) + Convert.ToUInt32(hidId.HidPageNumber, 16) * 65536;
                //            var b = Calculations.MacroToBytes(macrosBody.type.id, keyInt);
                //            t.AddRange(b);
                //        }
                //    }
                //}

                val.Files.Add(item.button.hidCode, t.AddEnds());
            }

            return val;
        }

        static byte[] AddEnds(this List<byte> val)
        {
            var end = Convert.ToByte(255);

            val.Add(end);
            val.Add(end);
            val.Add(end);
            val.Add(end);
            val.Add(end);

            return val.ToArray();
        }

        static ProcessMacrosModel LanguageModifierProcess(this ProcessMacrosModel val)
        {
            foreach (var item in val.UserSettings.linkedLanguages)
            {
                var t = LanguageModifierCreate(val.StaticProperties, item.languageId, val.UserSettings.linkedLanguages);
                val.LinkedLanguages.Add(t);
            }

            return val;
        }

        static Macros LanguageModifierCreate(StaticProperties staticProperties, int languageId, List<LinkedLanguage> linkedLanguages)
        {
            var res = new Macros();

            var linkedLanguageKeys = new Dictionary<int, string>();

            //languageMofiffiers.Add(0, "Ctrl");
            //languageMofiffiers.Add(1, "Ctrl + Shift");
            //languageMofiffiers.Add(2, "Left Alt + Shift");

            linkedLanguageKeys.Add(0, "0"); //"0");
            linkedLanguageKeys.Add(1, "1"); //"1");
            linkedLanguageKeys.Add(2, "2"); //"2");
            linkedLanguageKeys.Add(3, "3"); //"3");
            linkedLanguageKeys.Add(4, "4"); //"4");
            linkedLanguageKeys.Add(5, "5"); //"5");
            linkedLanguageKeys.Add(6, "6"); //"6");
            linkedLanguageKeys.Add(7, "7"); //"7");
            linkedLanguageKeys.Add(8, "8"); //"8");
            linkedLanguageKeys.Add(9, "9"); //"9");
            linkedLanguageKeys.Add(10, "`");// "~");
            //linkedLanguageKeys.Add(11, );// "Grave Accent");

            var macroCtrlStart = new Macros();
            macroCtrlStart.macrosBody.Add(new MacrosBody() { id = 1, type = staticProperties.macroTypePress, value = "Ctrl" });
            macroCtrlStart.macrosBody.Add(new MacrosBody() { id = 2, type = staticProperties.macroTypeDelay, value = "5" });

            var macroCtrlEnd = new Macros();
            macroCtrlEnd.macrosBody.Add(new MacrosBody() { id = 8, type = staticProperties.macroTypeDelay, value = "5" });
            macroCtrlEnd.macrosBody.Add(new MacrosBody() { id = 9, type = staticProperties.macroTypeRelease, value = "Ctrl" });

            var macroCtrlShiftStart = new Macros();
            macroCtrlShiftStart.macrosBody.Add(new MacrosBody() { id = 1, type = staticProperties.macroTypePress, value = "Ctrl" });
            macroCtrlShiftStart.macrosBody.Add(new MacrosBody() { id = 2, type = staticProperties.macroTypeDelay, value = "5" });
            macroCtrlShiftStart.macrosBody.Add(new MacrosBody() { id = 3, type = staticProperties.macroTypePress, value = "Shift" });
            macroCtrlShiftStart.macrosBody.Add(new MacrosBody() { id = 4, type = staticProperties.macroTypeDelay, value = "5" });

            var macroCtrlShiftEnd = new Macros();
            macroCtrlShiftEnd.macrosBody.Add(new MacrosBody() { id = 8, type = staticProperties.macroTypeDelay, value = "5" });
            macroCtrlShiftEnd.macrosBody.Add(new MacrosBody() { id = 9, type = staticProperties.macroTypeRelease, value = "Shift" });
            macroCtrlShiftEnd.macrosBody.Add(new MacrosBody() { id = 10, type = staticProperties.macroTypeDelay, value = "5" });
            macroCtrlShiftEnd.macrosBody.Add(new MacrosBody() { id = 11, type = staticProperties.macroTypeRelease, value = "Ctrl" });

            var macroLeftAltShiftStart = new Macros();
            macroLeftAltShiftStart.macrosBody.Add(new MacrosBody() { id = 1, type = staticProperties.macroTypePress, value = "Alt" });
            macroLeftAltShiftStart.macrosBody.Add(new MacrosBody() { id = 2, type = staticProperties.macroTypeDelay, value = "5" });
            macroLeftAltShiftStart.macrosBody.Add(new MacrosBody() { id = 3, type = staticProperties.macroTypePress, value = "Shift" });
            macroLeftAltShiftStart.macrosBody.Add(new MacrosBody() { id = 4, type = staticProperties.macroTypeDelay, value = "5" });

            var macroLeftAltShiftEnd = new Macros();
            macroLeftAltShiftEnd.macrosBody.Add(new MacrosBody() { id = 8, type = staticProperties.macroTypeDelay, value = "5" });
            macroLeftAltShiftEnd.macrosBody.Add(new MacrosBody() { id = 9, type = staticProperties.macroTypeRelease, value = "Shift" });
            macroLeftAltShiftEnd.macrosBody.Add(new MacrosBody() { id = 10, type = staticProperties.macroTypeDelay, value = "5" });
            macroLeftAltShiftEnd.macrosBody.Add(new MacrosBody() { id = 11, type = staticProperties.macroTypeRelease, value = "Alt" });

            var linkedLanguage = linkedLanguages.Where(z => z.languageId == languageId).SingleOrDefault();

            var macroLanguageKey = new Macros();

            if (linkedLanguage is not null)
            {
                var t = linkedLanguageKeys[linkedLanguage.languageKeyId];

                macroLanguageKey.macrosBody.Add(new MacrosBody() { id = 5, type = staticProperties.macroTypePress, value = t });
                macroLanguageKey.macrosBody.Add(new MacrosBody() { id = 6, type = staticProperties.macroTypeDelay, value = "5" });
                macroLanguageKey.macrosBody.Add(new MacrosBody() { id = 7, type = staticProperties.macroTypeRelease, value = t });

                res.id = 100_000 + linkedLanguage.languageId;
                res.button.hidId = 100_000 + linkedLanguage.languageId;
                res.button.hidCode = (100_000 + linkedLanguage.languageId).ToString();
                res.language = new Language() { id = languageId };

                switch (linkedLanguage.languageMofiffierId)
                {
                    case 0:
                        res.macrosBody.AddRange(macroCtrlStart.macrosBody);
                        res.macrosBody.AddRange(macroLanguageKey.macrosBody);
                        res.macrosBody.AddRange(macroCtrlEnd.macrosBody);
                        break;

                    case 1:
                        res.macrosBody.AddRange(macroCtrlShiftStart.macrosBody);
                        res.macrosBody.AddRange(macroLanguageKey.macrosBody);
                        res.macrosBody.AddRange(macroCtrlShiftEnd.macrosBody);
                        break;

                    case 2:
                        res.macrosBody.AddRange(macroLeftAltShiftStart.macrosBody);
                        res.macrosBody.AddRange(macroLanguageKey.macrosBody);
                        res.macrosBody.AddRange(macroLeftAltShiftEnd.macrosBody);
                        break;
                }
            }

            return res;
        }
    }
    public class ProcessMacrosModel
    {
        public UserSettingsModel UserSettings { get; set; } = new UserSettingsModel();
        public StaticProperties StaticProperties { get; set; }
        public List<Macros> LinkedLanguages { get; set; } = new List<Macros>();
        public string PinCode { get; set; } = string.Empty;
        public Language[] Languages { get; set; } = new Language[0];
        public List<Models.Page> Pages { get; set; } = new List<Models.Page>();
        public List<Macros> MacrosExternal { get; set; } = new List<Macros>();
        public List<Macros> MacrosText { get; set; } = new List<Macros>();
        public List<Macros> MacrosGeneral { get; set; } = new List<Macros>();
        public Dictionary<string, byte[]> Files { get; set; } = new Dictionary<string, byte[]>();
    }
}
