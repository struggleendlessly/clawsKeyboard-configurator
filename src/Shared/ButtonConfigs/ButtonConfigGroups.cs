namespace ckEditor2.Shared.ButtonConfigs
{
    public record ButtonConfigGroups
    {
        public static Dictionary<string, MatrixConfig> matrixConfigs = new Dictionary<string, MatrixConfig>();
        public static Dictionary<string, MatrixConfig> matrixConfigsRight = new Dictionary<string, MatrixConfig>();
        static ButtonConfigGroups()
        {
            matrixConfigs.Add(StaticValues.groupABC, new MatrixConfig(lengthColumns: 9, height:100, width:100, x:10));
            matrixConfigs.Add(StaticValues.groupSymbols, new MatrixConfig(lengthRows: 1, lengthColumns: 11, height: 80, width: 80, x: 10));
            matrixConfigs.Add(StaticValues.groupNumbers, new MatrixConfig(lengthRows: 2, lengthColumns: 5, height: 100, width: 100, x: 230));
            matrixConfigs.Add(StaticValues.groupFunctional, new MatrixConfig(lengthRows: 4, lengthColumns: 6, height: 100, width: 150, x: 25, viewBoxHight: 660));
            matrixConfigs.Add(StaticValues.groupMedia, new MatrixConfig(lengthRows: 4, lengthColumns: 6, height: 100, width: 150, x: 25, viewBoxHight: 660));
            matrixConfigs.Add(StaticValues.groupFunctionalF, new MatrixConfig(lengthRows: 4, lengthColumns: 6, height: 100, width: 100, x: 200));
            matrixConfigs.Add(StaticValues.groupClaws, new MatrixConfig(lengthRows: 2, lengthColumns: 3, height: 100, width: 200, x: 200));
            matrixConfigs.Add(StaticValues.groupClawsLayers, new MatrixConfig(lengthRows: 3, lengthColumns: 5, height: 100, width: 150, x: 10));
        }

        public static MatrixConfig Get(string key)
        {
            var res = matrixConfigs[key];

            return res;
        }

        public static string GetIdRect(string keyGroup, string id)
        {
            var res = $"svg_{keyGroup}_rect_{id}";
            return res;
        }

        public static string GetIdText(string keyGroup, string id)
        {
            var res = $"svgsvg_{keyGroup}_text_{id}";
            return res;
        }

        public static string GetIdTextSpan1(string keyGroup, string id)
        {
            var res = $"svgsvg_{keyGroup}_textSpan1_{id}";
            return res;
        }

        public static string GetIdTextSpan2(string keyGroup, string id)
        {
            var res = $"svgsvg_{keyGroup}_textSpan2_{id}";
            return res;
        }

        public static string GetIdTextSpan3(string keyGroup, string id)
        {
            var res = $"svgsvg_{keyGroup}_textSpan3_{id}";
            return res;
        }
    }
}