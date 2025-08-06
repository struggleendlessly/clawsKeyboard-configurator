using ckEditor2.Shared.DTO;
using ckEditor2.Shared.Models.UserSettingsModel;

namespace ckEditor2.Shared.Logic
{
    public static class Calculations
    {
        public static uint CaculateHardwareValue(
            List<Models.Page> pages,
            string hidPageNumber,
            int hidId)
        {
            // #define KEY_NONE (0x0000U | PAGE_KEYBOARD) // No key pressed
            uint res = 458752;
            var hidCode = pages?.
                Where(z => string.Equals(z.hidPageNumber, hidPageNumber, StringComparison.CurrentCultureIgnoreCase))?.
                SingleOrDefault()?.
                buttons?.
                Where(z => z.hidId == hidId).SingleOrDefault()?.
                hidCode;

            if (!string.IsNullOrEmpty(hidPageNumber) && !string.IsNullOrEmpty(hidCode))
            {
                res = Convert.ToUInt32(hidPageNumber, 16) * 65536 + Convert.ToUInt32(hidCode, 16);
            }

            return res;
        }

        public static Models.Page MacrosToPage(List<Macros> macros)
        {
            var res = new Models.Page();
            res.hidPageNumber = StaticValues.hidPageNumberMacros;
            res.title = "Macros";

            foreach (var mac in macros)
            {
                res.buttons.Add(mac.button);
            }

            return res;
        }

        public static byte[] ToBytes(string val)
        {
            var res = new List<byte>();

            var list = val.ToArray();

            for (int i = 0; i < list.Length; i += 2)
            {
                var b = $"{list[i]}{list[i + 1]}";
                var t = Convert.ToByte(b, 16);
                res.Add(t);
            }

            return res.ToArray();
        }

        public static byte[] MacroToBytes(
            int command,
            uint key)
        {
            var res = new List<byte>();

            var keyByte = BitConverter.GetBytes(key);
            var commandByte = Convert.ToByte(command);
            res.Add(commandByte);
            res.AddRange(keyByte);


            return res.ToArray();
        }

        public static byte[] MacroBodyToBytes(
            this List<MacrosBody> macrosBodies,
            ProcessMacrosModel val)
        {
            var res = new List<byte>();

            var hids =
                    val.
                    Pages.
                    SelectMany(
                            z => z.buttons,
                            (a, b) => new HidPageLanguageDTO()
                            {
                                Button = b,
                                HidPageNumber = a.hidPageNumber,
                                Language = b.languages
                            }).
                    ToList();

            foreach (var macrosBody in macrosBodies)
            {
                if (macrosBody.type.id == val.StaticProperties.macroTypeDelay.id)
                {
                    var delay = Calculations.MacroToBytes(val.StaticProperties.macroTypeDelay.id, Convert.ToUInt32(macrosBody.value));
                    res.AddRange(delay);
                }
                else
                {
                    var hidId =
                            hids.
                            Where(z => z.Language.Any(x => x.valueOriginal.Contains(macrosBody.value, StringComparison.OrdinalIgnoreCase)) ||
                                  z.Button.titleShort.Equals(macrosBody.value, StringComparison.OrdinalIgnoreCase)).
                            FirstOrDefault();

                    if (hidId is not null)
                    {
                        uint keyInt = Convert.ToUInt32(hidId.Button.hidCode, 16) + Convert.ToUInt32(hidId.HidPageNumber, 16) * 65536;
                        var b = Calculations.MacroToBytes(macrosBody.type.id, keyInt);
                        res.AddRange(b);
                    }
                }
            }

            return res.ToArray();
        }
    }
}
