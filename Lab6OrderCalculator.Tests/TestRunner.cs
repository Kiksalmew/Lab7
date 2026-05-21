using System;

namespace Lab6OrderCalculator
{
    /// <summary>
    /// Запускает один тест, выводит результат, ведёт счётчики.
    /// </summary>
    public static class TestRunner
    {
        public static int Passed { get; private set; }
        public static int Failed { get; private set; }
        public static int Skipped { get; private set; }

        /// <summary>
        /// Выполняет тест. Если skip=true — отображает как пропущенный.
        /// </summary>
        public static void Run(string name, Action test, bool skip = false, string skipReason = null)
        {
            if (skip)
            {
                Skipped++;
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" [ПРОПУЩЕН] " + name +
                                  (skipReason != null ? " (" + skipReason + ")" : ""));
                Console.ResetColor();
                return;
            }

            try
            {
                test();

                Passed++;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(" [OK] " + name);
            }
            catch (AssertException ex)
            {
                Failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" [FAIL] " + name);
                Console.WriteLine(" " + ex.Message);
            }
            catch (Exception ex)
            {
                Failed++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(" [ERROR] " + name);
                Console.WriteLine(" " + ex.GetType().Name + ": " + ex.Message);
            }
            finally
            {
                Console.ResetColor();
            }
        }

        /// <summary>
        /// Печатает заголовок группы тестов.
        /// </summary>
        public static void Category(string name)
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--- " + name + " ---");
            Console.ResetColor();
        }

        /// <summary>
        /// Выводит итоговую статистику.
        /// </summary>
        public static void PrintSummary()
        {
            Console.WriteLine();
            Console.WriteLine(new string('=', 50));

            Console.ForegroundColor = Failed == 0 ? ConsoleColor.Green : ConsoleColor.Red;

            Console.WriteLine(string.Format(
                "Итого: {0} пройдено | {1} провалено | {2} пропущено",
                Passed, Failed, Skipped));

            Console.ResetColor();
            Console.WriteLine(new string('=', 50));
        }
    }
}