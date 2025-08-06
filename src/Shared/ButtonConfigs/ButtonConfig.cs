namespace ckEditor2.Shared.ButtonConfigs
{

    public record ButtonConfig
    {
        public static Dictionary<string, MatrixConfig> matrixConfigsLeft = new Dictionary<string, MatrixConfig>();
        public static Dictionary<string, MatrixConfig> matrixConfigsRight = new Dictionary<string, MatrixConfig>();
        static ButtonConfig()
        {
            //settings for rows left
            matrixConfigsLeft.Add("0", new MatrixConfig(20, 110, 5));
            matrixConfigsLeft.Add("1", new MatrixConfig(70, 110, 5));
            matrixConfigsLeft.Add("2", new MatrixConfig(70, 60, 5));
            matrixConfigsLeft.Add("3", new MatrixConfig(70, 10, 5));
            matrixConfigsLeft.Add("4", new MatrixConfig(70, 90, 5));
            matrixConfigsLeft.Add("5", new MatrixConfig(70, 60, 6));
            matrixConfigsLeft.Add("6", new MatrixConfig(70, 90, 5));
            matrixConfigsLeft.Add("7", new MatrixConfig(70, 200, 3));
            matrixConfigsLeft.Add("8", new MatrixConfig(70, 310, 1));
            matrixConfigsLeft.Add("9", new MatrixConfig(70, 420, 1));
            matrixConfigsLeft.Add("10", new MatrixConfig(70, 530, 1));

            //settings for buttons left
            matrixConfigsLeft.Add("0_0", new MatrixConfig(0, -50, 0));
            matrixConfigsLeft.Add("1_0", new MatrixConfig(-50, -50, 0));
            matrixConfigsLeft.Add("2_0", new MatrixConfig(-50, 0, 0));
            matrixConfigsLeft.Add("3_0", new MatrixConfig(-50, 0, 0, 50, 50));
            matrixConfigsLeft.Add("4_0", new MatrixConfig(0, -30, 0));
            matrixConfigsLeft.Add("6_0", new MatrixConfig(0, -30, 0));

            matrixConfigsLeft.Add("1_1", new MatrixConfig(0, 0, 0));
            matrixConfigsLeft.Add("1_2", new MatrixConfig(0, 0, 0));
            matrixConfigsLeft.Add("1_3", new MatrixConfig(-50, 0, 0, 50));
            matrixConfigsLeft.Add("1_4", new MatrixConfig(-50, 0, 0, 50));
            matrixConfigsLeft.Add("1_5", new MatrixConfig(-50, 0, 0, 50));

            matrixConfigsLeft.Add("2_4", new MatrixConfig(0, 0, 0, 0, 50));
            matrixConfigsLeft.Add("2_5", new MatrixConfig(0, 50, 0, 0, 0));

            matrixConfigsLeft.Add("3_1", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsLeft.Add("3_2", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsLeft.Add("3_3", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsLeft.Add("3_4", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsLeft.Add("3_5", new MatrixConfig(0, 100, 0, 0, 0));

            matrixConfigsLeft.Add("4_5", new MatrixConfig(0, 20, 0, 0, 0));
            matrixConfigsLeft.Add("5_5", new MatrixConfig(0, 20, 0, 0, 0));
            matrixConfigsLeft.Add("5_6", new MatrixConfig(0, 20, 0, 0, 0));
            matrixConfigsLeft.Add("6_5", new MatrixConfig(0, 20, 0, 0, 0));

            matrixConfigsLeft.Add("8_1", new MatrixConfig(0, 0, 0, 0, 50));
            matrixConfigsLeft.Add("9_1", new MatrixConfig(0, 0, 0, 0, 50));
            matrixConfigsLeft.Add("10_1", new MatrixConfig(0, 0, 0, 0, 50));

            //settings for rows right
            matrixConfigsRight.Add("0", new MatrixConfig(30, 110, 5));
            matrixConfigsRight.Add("1", new MatrixConfig(80, 110, 5));
            matrixConfigsRight.Add("2", new MatrixConfig(80, 60, 5));
            matrixConfigsRight.Add("3", new MatrixConfig(80, 10, 5));
            matrixConfigsRight.Add("4", new MatrixConfig(80, 90, 5));
            matrixConfigsRight.Add("5", new MatrixConfig(80, 60, 6));
            matrixConfigsRight.Add("6", new MatrixConfig(80, 90, 5));
            matrixConfigsRight.Add("7", new MatrixConfig(80, 200, 3));
            matrixConfigsRight.Add("8", new MatrixConfig(80, 310, 1));
            matrixConfigsRight.Add("9", new MatrixConfig(80, 420, 1));
            matrixConfigsRight.Add("10", new MatrixConfig(80, 530, 1));

            //settings for buttons right
            matrixConfigsRight.Add("0_0", new MatrixConfig(0, -50, 0));
            matrixConfigsRight.Add("1_0", new MatrixConfig(50, -50, 0));
            matrixConfigsRight.Add("2_0", new MatrixConfig(50, 0, 0));
            matrixConfigsRight.Add("3_0", new MatrixConfig(0, 0, 0, 50, 50));
            matrixConfigsRight.Add("4_0", new MatrixConfig(0, -30, 0));
            matrixConfigsRight.Add("6_0", new MatrixConfig(0, -30, 0));

            matrixConfigsRight.Add("1_1", new MatrixConfig(0, 0, 0));
            matrixConfigsRight.Add("1_2", new MatrixConfig(0, 0, 0));
            matrixConfigsRight.Add("1_3", new MatrixConfig(0, 0, 0, 50));
            matrixConfigsRight.Add("1_4", new MatrixConfig(0, 0, 0, 50));
            matrixConfigsRight.Add("1_5", new MatrixConfig(0, 0, 0, 50));

            matrixConfigsRight.Add("2_4", new MatrixConfig(0, 0, 0, 0, 50));
            matrixConfigsRight.Add("2_5", new MatrixConfig(0, 50, 0, 0, 0));

            matrixConfigsRight.Add("3_1", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsRight.Add("3_2", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsRight.Add("3_3", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsRight.Add("3_4", new MatrixConfig(0, 100, 0, 0, 0));
            matrixConfigsRight.Add("3_5", new MatrixConfig(0, 100, 0, 0, 0));

            matrixConfigsRight.Add("4_5", new MatrixConfig(0, 20, 0, 0, 0));
            matrixConfigsRight.Add("5_5", new MatrixConfig(0, 20, 0, 0, 0));
            matrixConfigsRight.Add("5_6", new MatrixConfig(0, 20, 0, 0, 0));
            matrixConfigsRight.Add("6_5", new MatrixConfig(0, 20, 0, 0, 0));

            matrixConfigsRight.Add("8_1", new MatrixConfig(0, 0, 0, 0, 50));
            matrixConfigsRight.Add("9_1", new MatrixConfig(0, 0, 0, 0, 50));
            matrixConfigsRight.Add("10_1", new MatrixConfig(0, 0, 0, 0, 50));
        }

        public static MatrixConfig GetL(int key)
        {
            var res = GetL(key.ToString());

            return res;
        }

        public static MatrixConfig GetL(string key)
        {
            var res = new MatrixConfig(0, 0, 0);

            if (matrixConfigsLeft.ContainsKey(key))
            {
                res = matrixConfigsLeft[key];
            }

            return res;
        }

        public static MatrixConfig GetR(int key)
        {
            var res = GetR(key.ToString());

            return res;
        }

        public static MatrixConfig GetR(string key)
        {
            var res = new MatrixConfig(0, 0, 0);

            if (matrixConfigsRight.ContainsKey(key))
            {
                res = matrixConfigsRight[key];
            }

            return res;
        }

        public static string GetIdRect(string id)
        {
            var res = $"svgLeft_rect_{id}";
            return res;
        }

        public static string GetIdText(string id)
        {
            var res = $"svgLeft_text_{id}";
            return res;
        }

        public static string GetIdTextSpan1(string id)
        {
            var res = $"svgLeft_textSpan1_{id}";
            return res;
        }

        public static string GetIdTextSpan2(string id)
        {
            var res = $"svgLeft_textSpan2_{id}";
            return res;
        }

        public static string GetIdTextSpan3(string id)
        {
            var res = $"svgLeft_textSpan3_{id}";
            return res;
        }

    }


}