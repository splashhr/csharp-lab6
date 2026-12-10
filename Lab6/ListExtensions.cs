using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>Расширяющие методы для списков.</summary>
    public static class ListExtensions
    {
        /// <summary>Считает сумму чётных чисел списка.</summary>
        /// <param name="numbers">Список чисел.</param>
        /// <returns>Сумма чётных чисел; 0, если их нет.</returns>
        /// <exception cref="ArgumentNullException">Список не передан.</exception>
        /// <exception cref="OverflowException">Сумма не помещается в <see cref="int"/>.</exception>
        public static int SumEven(this List<int> numbers)
        {
            ArgumentNullException.ThrowIfNull(numbers);

            var sum = 0;
            foreach (var number in numbers)
            {
                if (number % 2 == 0)
                {
                    sum = checked(sum + number);
                }
            }

            return sum;
        }
    }
}
