namespace Lab6OrderCalculator
{
    /// <summary>
    /// Статический класс с тестовыми методами для OrderCalculator.
    /// Каждый метод — один тест, следует паттерну AAA.
    /// </summary>
    public static class OrderCalculatorTests
    {
        private static System.Text.StringBuilder _log;

        private static void Setup(string testName)
        {
            _log = new System.Text.StringBuilder();
            _log.AppendLine("[INIT] " + testName);
        }

        private static void Teardown()
        {
            if (_log != null)
            {
                _log.AppendLine("[CLEANUP] Завершено.");
                _log = null;
            }
        }

        // ────── TryParseSubtotal

        public static void TryParseSubtotal_EmptyString_ReturnsFalse()
        {
            Setup(nameof(TryParseSubtotal_EmptyString_ReturnsFalse));

            bool ok = OrderCalculator.TryParseSubtotal(
                "", out _, out string error);

            Assert.IsFalse(ok);
            Assert.IsNotNull(error);

            Teardown();
        }

        public static void TryParseSubtotal_NonNumeric_ReturnsFalse()
        {
            Setup(nameof(TryParseSubtotal_NonNumeric_ReturnsFalse));

            bool ok = OrderCalculator.TryParseSubtotal(
                "abc", out _, out string error);

            Assert.IsFalse(ok);
            Assert.IsNotNull(error);

            Teardown();
        }

        public static void TryParseSubtotal_ValidNumber_ReturnsTrueAndValue()
        {
            bool ok = OrderCalculator.TryParseSubtotal(
                "1500.50", out decimal value, out string error);

            Assert.IsTrue(ok);
            Assert.IsNull(error);
            Assert.AreEqual(1500.50m, value);
        }

        public static void TryParseSubtotal_CommaDecimal_ReturnsTrueAndValue()
        {
            bool ok = OrderCalculator.TryParseSubtotal(
                "2000,00", out decimal value, out _);

            Assert.IsTrue(ok);
            Assert.AreEqual(2000.00m, value);
        }

        // ────── TryParseItemCount

        public static void TryParseItemCount_EmptyString_ReturnsFalse()
        {
            Setup(nameof(TryParseItemCount_EmptyString_ReturnsFalse));

            bool ok = OrderCalculator.TryParseItemCount(
                "", out _, out string error);

            Assert.IsFalse(ok);
            Assert.IsNotNull(error);

            Teardown();
        }

        public static void TryParseItemCount_Decimal_ReturnsFalse()
        {
            Setup(nameof(TryParseItemCount_Decimal_ReturnsFalse));

            bool ok = OrderCalculator.TryParseItemCount(
                "3.5", out _, out string error);

            Assert.IsFalse(ok);
            Assert.IsNotNull(error);

            Teardown();
        }

        public static void TryParseItemCount_ValidInteger_ReturnsTrueAndValue()
        {
            bool ok = OrderCalculator.TryParseItemCount(
                "5", out int value, out string error);

            Assert.IsTrue(ok);
            Assert.IsNull(error);
            Assert.AreEqual(5, value);
        }

        // ────── TryCalculate: валидация

        public static void TryCalculate_NegativeSubtotal_ReturnsError()
        {
            string error = OrderCalculator.TryCalculate(
                -1m, 1, "", false, false, out _);

            Assert.IsNotNull(error);
        }

        public static void TryCalculate_NegativeItemCount_ReturnsError()
        {
            string error = OrderCalculator.TryCalculate(
                500m, -1, "", false, false, out _);

            Assert.IsNotNull(error);
        }

        public static void TryCalculate_NonzeroSubtotalZeroItems_ReturnsError()
        {
            string error = OrderCalculator.TryCalculate(
                500m, 0, "", false, false, out _);

            Assert.IsNotNull(error);
        }

        // ────── Промокоды

        public static void TryCalculate_PromoSALE10_AppliesDiscount()
        {
            string error = OrderCalculator.TryCalculate(
                1000m, 1, "SALE10", false, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(900m, result.AfterDiscounts);
        }

        public static void TryCalculate_PromoSALE10_DiscountCappedAt500()
        {
            string error = OrderCalculator.TryCalculate(
                8000m, 1, "SALE10", false, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(7500m, result.AfterDiscounts);
            Assert.AreEqual(0m, result.DeliveryFee);
        }

        public static void TryCalculate_PromoFIX500_AppliesFixedDiscount()
        {
            string error = OrderCalculator.TryCalculate(
                2000m, 1, "FIX500", false, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(1500m, result.AfterDiscounts);
        }

        public static void TryCalculate_PromoFIX500_NeverNegative()
        {
            string error = OrderCalculator.TryCalculate(
                200m, 1, "FIX500", false, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(0m, result.AfterDiscounts);
        }

        public static void TryCalculate_UnknownPromo_NoDiscountApplied()
        {
            string error = OrderCalculator.TryCalculate(
                1000m, 1, "BADCODE", false, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(1000m, result.AfterDiscounts);
        }

        public static void TryCalculate_PromoLowerCase_SameAsUpper()
        {
            string error = OrderCalculator.TryCalculate(
                1000m, 1, "sale10", false, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(900m, result.AfterDiscounts);
        }

        // ────── VIP

        public static void TryCalculate_VipClient_AppliesFivePercentDiscount()
        {
            string error = OrderCalculator.TryCalculate(
                1000m, 1, "", true, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(950m, result.AfterDiscounts);
            Assert.AreEqual(0m, result.DeliveryFee);
        }

        public static void TryCalculate_VipWithPromo_BothDiscountsApplied()
        {
            string error = OrderCalculator.TryCalculate(
                1000m, 1, "SALE10", true, false,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(850m, result.AfterDiscounts);
            Assert.AreEqual(0m, result.DeliveryFee);
        }

        // ────── Доставка

        public static void TryCalculate_ExpressDelivery_Returns500Fee()
        {
            string error = OrderCalculator.TryCalculate(
                500m, 1, "", false, true,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(500m, result.DeliveryFee);
        }

        public static void TryCalculate_SubtotalAbove3000_FreeDelivery()
        {
            string error = OrderCalculator.TryCalculate(
                3000m, 1, "", false, true,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(0m, result.DeliveryFee);
        }

        public static void TryCalculate_VipExpressDelivery_FreeDelivery()
        {
            string error = OrderCalculator.TryCalculate(
                500m, 1, "", true, true,
                out OrderCalculator.SuccessResult result);

            Assert.IsNull(error);
            Assert.AreEqual(0m, result.DeliveryFee);
        }

        // ────── Параметризованный тест

        /// <summary>
        /// Проверяет итоговую сумму для различных комбинаций параметров.
        /// Поля строки: subtotal, promo, isVip, isExpress,
        /// ожид.AfterDiscounts, ожид.DeliveryFee, ожид.Total.
        /// </summary>
        public static void TryCalculate_VariousScenarios_CorrectTotals()
        {
            object[][] cases = new object[][]
            {
                // subtotal promo vip expr after fee total
                new object[]{ 1000m, "", false, false, 1000m, 250m, 1250m },
                new object[]{ 1000m, "SALE10", false, false, 900m, 250m, 1150m },
                new object[]{ 1000m, "FIX500", false, false, 500m, 250m, 750m },
                new object[]{ 1000m, "", true, false, 950m, 0m, 950m },
                new object[]{ 3000m, "", false, true, 3000m, 0m, 3000m },
                new object[]{ 500m, "", false, true, 500m, 500m, 1000m },
            };

            foreach (object[] c in cases)
            {
                decimal subtotal = (decimal)c[0];
                string promo = (string)c[1];
                bool isVip = (bool)c[2];
                bool isExpress = (bool)c[3];
                decimal expAfter = (decimal)c[4];
                decimal expFee = (decimal)c[5];
                decimal expTotal = (decimal)c[6];

                string error = OrderCalculator.TryCalculate(
                    subtotal, 1, promo, isVip, isExpress,
                    out OrderCalculator.SuccessResult result);

                Assert.IsNull(error,
                    string.Format("subtotal={0} promo={1} vip={2} express={3}",
                    subtotal, promo, isVip, isExpress));

                Assert.AreEqual(expAfter, result.AfterDiscounts,
                    string.Format("AfterDiscounts при subtotal={0} promo={1}",
                    subtotal, promo));

                Assert.AreEqual(expFee, result.DeliveryFee,
                    string.Format("DeliveryFee при subtotal={0} promo={1}",
                    subtotal, promo));

                Assert.AreEqual(expTotal, result.Total,
                    string.Format("Total при subtotal={0} promo={1}",
                    subtotal, promo));
            }
        }

        // ────── Пропущенный тест

        public static void TryCalculate_PromoPercent15_AppliesDiscount()
        {
            // TODO: реализовать, когда появится промокод PERCENT15
            Assert.Fail("Тест не реализован.");
        }
    }
}