namespace Lab6OrderCalculator
{
    /// <summary>
    /// Параметризованные тесты для парсинговых методов OrderCalculator.
    /// </summary>
    public static class ParseTests
    {
        public static void TryParseSubtotal_VariousInputs()
        {
            object[][] cases = new object[][]
            {
                new object[]{ "100", true, 100.00m },
                new object[]{ "1500.5", true, 1500.50m },
                new object[]{ "2000,00", true, 2000.00m },
                new object[]{ "", false, 0m },
                new object[]{ "abc", false, 0m },
            };

            foreach (object[] c in cases)
            {
                string input = (string)c[0];
                bool expOk = (bool)c[1];
                decimal expValue = (decimal)c[2];

                bool ok = OrderCalculator.TryParseSubtotal(
                    input, out decimal value, out _);

                Assert.AreEqual(expOk, ok,
                    "TryParseSubtotal: неверный bool для ввода «" + input + "»");

                if (expOk)
                {
                    Assert.AreEqual(expValue, value,
                        "TryParseSubtotal: неверное значение для ввода «" + input + "»");
                }
            }
        }

        public static void TryParseItemCount_VariousInputs()
        {
            object[][] cases = new object[][]
            {
                new object[]{ "1", true, 1 },
                new object[]{ "10", true, 10 },
                new object[]{ "", false, 0 },
                new object[]{ "1.5", false, 0 },
                new object[]{ "abc", false, 0 },
            };

            foreach (object[] c in cases)
            {
                string input = (string)c[0];
                bool expOk = (bool)c[1];
                int expVal = (int)c[2];

                bool ok = OrderCalculator.TryParseItemCount(
                    input, out int value, out _);

                Assert.AreEqual(expOk, ok,
                    "TryParseItemCount: неверный bool для ввода «" + input + "»");

                if (expOk)
                {
                    Assert.AreEqual(expVal, value,
                        "TryParseItemCount: неверное значение для ввода «" + input + "»");
                }
            }
        }
    }
}