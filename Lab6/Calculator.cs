using System;

namespace Lab6
{
    /// <summary>Арифметические операции для делегата <see cref="MathOperation"/>.</summary>
    public static class Calculator
    {
        /// <summary>Складывает два числа.</summary>
        /// <param name="a">Первое слагаемое.</param>
        /// <param name="b">Второе слагаемое.</param>
        /// <returns>Сумма.</returns>
        /// <exception cref="OverflowException">Сумма не помещается в <see cref="int"/>.</exception>
        public static int Add(int a, int b)
        {
            return checked(a + b);
        }

        /// <summary>Вычитает второе число из первого.</summary>
        /// <param name="a">Уменьшаемое.</param>
        /// <param name="b">Вычитаемое.</param>
        /// <returns>Разность.</returns>
        /// <exception cref="OverflowException">Разность не помещается в <see cref="int"/>.</exception>
        public static int Subtract(int a, int b)
        {
            return checked(a - b);
        }

        /// <summary>Перемножает два числа.</summary>
        /// <param name="a">Первый множитель.</param>
        /// <param name="b">Второй множитель.</param>
        /// <returns>Произведение.</returns>
        /// <exception cref="OverflowException">Произведение не помещается в <see cref="int"/>.</exception>
        public static int Multiply(int a, int b)
        {
            return checked(a * b);
        }

        /// <summary>Выполняет переданную операцию над двумя числами.</summary>
        /// <param name="a">Первое число.</param>
        /// <param name="b">Второе число.</param>
        /// <param name="op">Операция, которую нужно выполнить.</param>
        /// <returns>Результат операции.</returns>
        /// <exception cref="ArgumentNullException">Операция не передана.</exception>
        public static int Calculate(int a, int b, MathOperation op)
        {
            ArgumentNullException.ThrowIfNull(op);
            return op(a, b);
        }
    }
}
