using System;

namespace Lab6OrderCalculator
{
    /// <summary>
    /// Простые проверки; при провале бросают AssertException.
    /// </summary>
    public static class Assert
    {
        public static void AreEqual<T>(T expected, T actual, string message = null)
        {
            if (!Equals(expected, actual))
            {
                Fail(message ?? string.Format("Ожидалось: {0}, получено: {1}", expected, actual));
            }
        }

        public static void IsNull(object obj, string message = null)
        {
            if (obj != null)
            {
                Fail(message ?? string.Format("Ожидался null, получено: {0}", obj));
            }
        }

        public static void IsNotNull(object obj, string message = null)
        {
            if (obj == null)
            {
                Fail(message ?? "Ожидалось не-null значение, получен null.");
            }
        }

        public static void IsTrue(bool condition, string message = null)
        {
            if (!condition)
            {
                Fail(message ?? "Ожидалось true, получено false.");
            }
        }

        public static void IsFalse(bool condition, string message = null)
        {
            if (condition)
            {
                Fail(message ?? "Ожидалось false, получено true.");
            }
        }

        public static void Fail(string message)
        {
            throw new AssertException(message ?? "Тест провалился.");
        }
    }

    public sealed class AssertException : Exception
    {
        public AssertException(string message) : base(message) { }
    }
}