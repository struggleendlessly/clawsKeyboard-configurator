using System.ComponentModel.DataAnnotations;

namespace ckEditor2.Shared.Models.UserSettingsModel
{
    public record UserSettingsModel
    {
        public List<LinkedLanguage> linkedLanguages { get; set; } = new();
        public List<Layer> layer { get; set; } = new();
        public List<Macros> macros { get; set; } = new();
        public List<GeneralSettings> generalSettings { get; set; } = new();
    }

    public record LinkedLanguage
    {
        public int languageMofiffierId { get; set; }
        public int languageKeyId { get; set; }
        public int languageId { get; set; }
    }

    public record GeneralSettings : SettingsType
    {
        public GeneralSettingsType type { get; set; } = new();
    }

    public record GeneralSettingsType : SettingsType
    {
        public string jsonMap { get; set; } = string.Empty;
    }

    public record Macros
    {
        public int id { get; set; }
        public int tapDelay { get; set; }
        public bool forceLanguageChange { get; set; }
        public Language language { get; set; } = new();
        public List<MacrosBody> macrosBody { get; set; } = new();
        public Models.Button button { get; set; } = new();
    }

    public record MacrosBody : SettingsType
    {
        public MacrosType type { get; set; } = new();
    }
    public record SettingsType
    {
        public int id { get; set; }
        [Required]
        public string value { get; set; } = string.Empty;
    }
    public record MacrosType : SettingsType
    {
        public long decCode { get; set; }
        public string binCode { get; set; } = string.Empty;
    }

    public record Layer
    {
        public int id { get; set; }
        public string title { get; set; } = string.Empty;
        public List<Page> page { get; set; } = new List<Page>();
        public List<MultiplyPressModel> multiplyPress { get; set; } = new();
        public List<ComboPress> comboPress { get; set; } = new();
    }

    public record Page
    {
        public string hidPageNumber { get; set; } = string.Empty;
        public List<Button> buttons { get; set; } = new List<Button>() { new Button()};
    }

    public record Button
    {
        public string matrixId { get; set; } = string.Empty;
        public string matrixHalf { get; set; } = string.Empty;
        public int hidId { get; set; }
    }

    public record MultiplyPressModel
    {
        public int id { get; set; }
        public string title { get; set; } = string.Empty;
        public int LayerId { get; set; }
        public bool IsUsePosition { get; set; }

        public Page ButtonTriggerVirtual { get; set; } = new();
        public uint ButtonTriggerHadware { get; set; } = new();
        public Page ButtonInstantVirtual { get; set; } = new();
        public uint ButtonInstantHardware { get; set; } = new();
        public Page ButtonResultVirtual { get; set; } = new();
        public uint ButtonResultHardware { get; set; } = new();

        public int NumberOfClicks { get; set; }
        public int ShowInstant { get; set; }
        public int TimeoutBetweenClicks { get; set; }
        public int TimePressIn { get; set; }
        public int TimePressOut { get; set; }
    }

    public record ComboPress
    {
        public int id { get; set; }
        public string title { get; set; } = string.Empty;
        public int LayerId { get; set; }

        public Button ButtonResult { get; set; } = new();
        public Button ButtonTrigger1 { get; set; } = new();
        public Button ButtonTrigger2 { get; set; } = new();
        public Button ButtonTrigger3 { get; set; } = new();
        public Button ButtonTrigger4 { get; set; } = new();
        public Button ButtonTrigger5 { get; set; } = new();
        public Button ButtonTrigger6 { get; set; } = new();

        public uint ShowTriggersOriginValues { get; set; }
        public uint TimeoutBetweenClicks { get; set; }
        public uint TimePressIn { get; set; }
        public uint TimePressOut { get; set; }
    }

    public static class UserSettingsModelExtensions
    {
        public static UserSettingsModel AddOrUpdate(
            this UserSettingsModel val,
            //string layerTitle,
            int layerNumber,
            string hidPageNumber,
            string matrixId,
            string matrixHalf,
            int hidId)
        {
            if (!string.IsNullOrEmpty(matrixId) && !string.IsNullOrEmpty(matrixHalf))
            {
                var res =
                    val.
                    layer.
                    Where(z => z.id == layerNumber).First().
                    //Update(layerTitle, layerNumber).
                    page.
                    RemoveDublicates(matrixId, matrixHalf, hidPageNumber).
                    Add(hidPageNumber).
                    buttons.
                    Update(matrixId, matrixHalf, hidId);
            }

            return val;
        }

        public static GeneralSettings Get(
            this List<GeneralSettings> val,
            string typeName,
            List<GeneralSettingsType> typeList
            )
        {
            var type = typeList.Get(typeName);
            var t = val.Get(type);

            return t;
        }

        public static GeneralSettings Get(
            this List<GeneralSettings> val,
            GeneralSettingsType type)
        {
            var t = val.Where(z => z.type.id == type.id).SingleOrDefault();

            //if (t is null)
            //{
            //    t = new GeneralSettings() { type = type, value = "0"};
            //    val.Add(t);
            //}

            return t;
        }

        public static MacrosType Get(
            this List<MacrosType> val,
            int id)
        {
            var t = val.Where(z => z.id == id).Single();

            return t;
        }

        public static MacrosType Get(
            this List<MacrosType> val,
            string typeName)
        {
            var t = val.Where(z => z.value.Equals(typeName, StringComparison.OrdinalIgnoreCase)).SingleOrDefault();

            return t;
        }
        public static GeneralSettingsType Get(
            this List<GeneralSettingsType> val,
            string typeName)
        {
            var t = val.Where(z => z.value.Equals(typeName, StringComparison.OrdinalIgnoreCase)).SingleOrDefault();

            return t;
        }

        public static Layer Get(
            this List<Layer> val,
            int layerId)
        {
            var t = val.Where(z => z.id == layerId).SingleOrDefault(new Layer());

            return t;
        }

        public static List<Layer> Delete(
            this List<Layer> val,
            int layerId)
        {
            var t = val.Where(z => z.id == layerId).Single();
            val.Remove(t);

            return val;
        }

        public static List<Macros> Delete(
            this List<Macros> val,
            int layerId)
        {
            var t = val.Where(z => z.id == layerId).Single();
            val.Remove(t);

            return val;
        }

        public static Layer Update(
            this List<Layer> val,
            string layerTitle,
            int layerId
            )
        {

            var t = val.Where(z => z.id == layerId).SingleOrDefault();

            if (t is null)
            {
                t = new Layer() { id = layerId, title = layerTitle };
                val.Add(t);
            }
            else
            {
                val.Remove(t);
                t.id = layerId;
                t.title = layerTitle;
                val.Add(t);
            }

            return t;
        }

        public static Layer Update(
            this List<Layer> val,
            int layerIdOld,
            int layerIdNew
            )
        {
            var t = val.Where(z => z.id == layerIdOld).Single();

            if (t is not null)
            {
                val.Remove(t);
                t.id = layerIdNew;
                val.Add(t);
            }

            return t;
        }

        public static Page Add(
            this List<Page> val,
            string hidPageNumber)
        {

            var t = val.Where(z => string.Equals(z.hidPageNumber, hidPageNumber, StringComparison.CurrentCultureIgnoreCase)).SingleOrDefault();

            if (t is null)
            {
                t = new Page() { hidPageNumber = hidPageNumber };
                val.Add(t);
            }

            return t;
        }

        public static List<Page> RemoveDublicates(
            this List<Page> val,
            string matrixId,
            string matrixHalf,
            string hidPageNumber
)
        {
            var t =
                val.
                Where(z => !z.hidPageNumber.Equals(hidPageNumber, StringComparison.OrdinalIgnoreCase)).
                SelectMany(z => z.buttons, (z, o) => new { hidPageNumber = z.hidPageNumber, button = o }).
                Where(z => z.button.matrixId.Equals(matrixId, StringComparison.CurrentCultureIgnoreCase) &&
                           z.button.matrixHalf.Equals(matrixHalf, StringComparison.CurrentCultureIgnoreCase)).
                ToList();

            foreach (var item in t)
            {
                Console.WriteLine(item.hidPageNumber);
                val.
                Where(z => z.hidPageNumber.Equals(item.hidPageNumber, StringComparison.OrdinalIgnoreCase)).
                Single().
                buttons.
                Remove(item.button);
            }

            return val;
        }

        public static Button Update(
            this List<Button> val,
            string matrixId,
            string matrixHalf,
            int hidId)
        {
            var search =
                val.
                FindIndex(z =>
                    string.Equals(z.matrixId, matrixId, StringComparison.CurrentCultureIgnoreCase) &&
                    string.Equals(z.matrixHalf, matrixHalf, StringComparison.CurrentCultureIgnoreCase)
                    );

            var t = new Button() { matrixId = matrixId, matrixHalf = matrixHalf, hidId = hidId };

            if (search == -1)
            {
                val.Add(t);
            }
            else
            {
                val[search] = t;
            }

            return t;
        }

        public static List<Macros> Add(
            this List<Macros> val,
            int id,
            string title,
            List<MacrosBody> macrosBody
            )
        {
            var t = val;
            if (t.Count == 0)
            {
                val.Add(new Macros()
                {
                    id = id,
                    //title = title,
                    macrosBody = macrosBody
                });
            }

            return val;
        }
    }
}
