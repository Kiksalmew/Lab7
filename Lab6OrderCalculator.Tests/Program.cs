using System;

namespace Lab6OrderCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тестирование OrderCalculator");
            Console.WriteLine(new string('=', 50));

            // ── Задание 2
            TestRunner.Category("Базовый сценарий");
            TestRunner.Run(
                "TryCalculate_NoPromoNoVipNoExpress_Returns250Delivery",
                () =>
                {
                    string e = OrderCalculator.TryCalculate(
                        1000m, 2, "", false, false,
                        out OrderCalculator.SuccessResult r);

                    Assert.IsNull(e);
                    Assert.AreEqual(1000m, r.AfterDiscounts);
                    Assert.AreEqual(250m, r.DeliveryFee);
                    Assert.AreEqual(1250m, r.Total);
                });

            // ── Задание 3
            TestRunner.Category("Валидация — TryParseSubtotal");

            TestRunner.Run("TryParseSubtotal_EmptyString_ReturnsFalse",
                OrderCalculatorTests.TryParseSubtotal_EmptyString_ReturnsFalse);

            TestRunner.Run("TryParseSubtotal_NonNumeric_ReturnsFalse",
                OrderCalculatorTests.TryParseSubtotal_NonNumeric_ReturnsFalse);

            TestRunner.Run("TryParseSubtotal_ValidNumber_ReturnsTrueAndValue",
                OrderCalculatorTests.TryParseSubtotal_ValidNumber_ReturnsTrueAndValue);

            TestRunner.Run("TryParseSubtotal_CommaDecimal_ReturnsTrueAndValue",
                OrderCalculatorTests.TryParseSubtotal_CommaDecimal_ReturnsTrueAndValue);

            TestRunner.Category("Валидация — TryParseItemCount");

            TestRunner.Run("TryParseItemCount_EmptyString_ReturnsFalse",
                OrderCalculatorTests.TryParseItemCount_EmptyString_ReturnsFalse);

            TestRunner.Run("TryParseItemCount_Decimal_ReturnsFalse",
                OrderCalculatorTests.TryParseItemCount_Decimal_ReturnsFalse);

            TestRunner.Run("TryParseItemCount_ValidInteger_ReturnsTrueAndValue",
                OrderCalculatorTests.TryParseItemCount_ValidInteger_ReturnsTrueAndValue);

            TestRunner.Category("Валидация — TryCalculate");

            TestRunner.Run("TryCalculate_NegativeSubtotal_ReturnsError",
                OrderCalculatorTests.TryCalculate_NegativeSubtotal_ReturnsError);

            TestRunner.Run("TryCalculate_NegativeItemCount_ReturnsError",
                OrderCalculatorTests.TryCalculate_NegativeItemCount_ReturnsError);

            TestRunner.Run("TryCalculate_NonzeroSubtotalZeroItems_ReturnsError",
                OrderCalculatorTests.TryCalculate_NonzeroSubtotalZeroItems_ReturnsError);

            // ── Задание 4
            TestRunner.Category("Промокоды");

            TestRunner.Run("TryCalculate_PromoSALE10_AppliesDiscount",
                OrderCalculatorTests.TryCalculate_PromoSALE10_AppliesDiscount);

            TestRunner.Run("TryCalculate_PromoSALE10_DiscountCappedAt500",
                OrderCalculatorTests.TryCalculate_PromoSALE10_DiscountCappedAt500);

            TestRunner.Run("TryCalculate_PromoFIX500_AppliesFixedDiscount",
                OrderCalculatorTests.TryCalculate_PromoFIX500_AppliesFixedDiscount);

            TestRunner.Run("TryCalculate_PromoFIX500_NeverNegative",
                OrderCalculatorTests.TryCalculate_PromoFIX500_NeverNegative);

            TestRunner.Run("TryCalculate_UnknownPromo_NoDiscountApplied",
                OrderCalculatorTests.TryCalculate_UnknownPromo_NoDiscountApplied);

            TestRunner.Run("TryCalculate_PromoLowerCase_SameAsUpper",
                OrderCalculatorTests.TryCalculate_PromoLowerCase_SameAsUpper);

            TestRunner.Category("VIP-скидка");

            TestRunner.Run("TryCalculate_VipClient_AppliesFivePercentDiscount",
                OrderCalculatorTests.TryCalculate_VipClient_AppliesFivePercentDiscount);

            TestRunner.Run("TryCalculate_VipWithPromo_BothDiscountsApplied",
                OrderCalculatorTests.TryCalculate_VipWithPromo_BothDiscountsApplied);

            TestRunner.Category("Доставка");

            TestRunner.Run("TryCalculate_ExpressDelivery_Returns500Fee",
                OrderCalculatorTests.TryCalculate_ExpressDelivery_Returns500Fee);

            TestRunner.Run("TryCalculate_SubtotalAbove3000_FreeDelivery",
                OrderCalculatorTests.TryCalculate_SubtotalAbove3000_FreeDelivery);

            TestRunner.Run("TryCalculate_VipExpressDelivery_FreeDelivery",
                OrderCalculatorTests.TryCalculate_VipExpressDelivery_FreeDelivery);

            // ── Задание 5
            TestRunner.Category("Параметризованный сводный тест");

            TestRunner.Run(
                "TryCalculate_VariousScenarios_CorrectTotals (6 наборов)",
                OrderCalculatorTests.TryCalculate_VariousScenarios_CorrectTotals);

            // ── Задание 7
            TestRunner.Category("Пропущенные тесты (аналог [Ignore])");

            TestRunner.Run(
                "TryCalculate_PromoPercent15_AppliesDiscount",
                OrderCalculatorTests.TryCalculate_PromoPercent15_AppliesDiscount,
                skip: true,
                skipReason: "PERCENT15 не реализован в текущей версии");

            // ── Задание 8
            TestRunner.Category("ParseTests — параметризованный парсинг");

            TestRunner.Run(
                "TryParseSubtotal_VariousInputs (5 наборов)",
                ParseTests.TryParseSubtotal_VariousInputs);

            TestRunner.Run(
                "TryParseItemCount_VariousInputs (5 наборов)",
                ParseTests.TryParseItemCount_VariousInputs);

            // ── Итог
            TestRunner.PrintSummary();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}