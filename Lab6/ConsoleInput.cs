using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Lab6
{
    /// <summary>Ввод данных с клавиатуры с проверкой: при ошибке вопрос повторяется.</summary>
    internal static class ConsoleInput
    {
        /// <summary>Читает целое число из заданного диапазона.</summary>
        /// <param name="prompt">Текст вопроса.</param>
        /// <param name="minValue">Наименьшее допустимое значение.</param>
        /// <param name="maxValue">Наибольшее допустимое значение.</param>
        /// <returns>Введённое число.</returns>
        public static int ReadInt32(string prompt, int minValue, int maxValue)
        {
            bool isNumber;
            int value;
            while (true)
            {
                Console.Write(prompt);
                isNumber = int.TryParse(ReadLine(), CultureInfo.InvariantCulture, out value);
                if (isNumber && value >= minValue && value <= maxValue)
                {
                    return value;
                }

                Console.WriteLine($"Нужно целое число от {minValue} до {maxValue}.");
            }
        }

        /// <summary>Читает непустую строку.</summary>
        /// <param name="prompt">Текст вопроса.</param>
        /// <returns>Введённая строка.</returns>
        public static string ReadText(string prompt)
        {
            string text;
            while (true)
            {
                Console.Write(prompt);
                text = ReadLine();
                if (text.Trim().Length > 0)
                {
                    return text;
                }

                Console.WriteLine("Строка не должна быть пустой.");
            }
        }

        /// <summary>Читает непустой список целых чисел, записанных через пробел.</summary>
        /// <param name="prompt">Текст вопроса.</param>
        /// <returns>Список введённых чисел.</returns>
        public static List<int> ReadIntList(string prompt)
        {
            List<int> numbers;
            while (true)
            {
                Console.Write(prompt);
                if (TryParseIntList(ReadLine(), out numbers) && numbers.Count > 0)
                {
                    return numbers;
                }

                Console.WriteLine("Нужно ввести целые числа через пробел, например: 1 2 3 4.");
            }
        }

        /// <summary>Пытается разобрать строку с целыми числами через пробел.</summary>
        /// <param name="text">Исходная строка.</param>
        /// <param name="numbers">Разобранные числа.</param>
        /// <returns><see langword="true"/>, если все части строки — целые числа.</returns>
        private static bool TryParseIntList(string text, out List<int> numbers)
        {
            numbers = new List<int>();
            int number;
            foreach (var part in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (!int.TryParse(part, CultureInfo.InvariantCulture, out number))
                {
                    return false;
                }

                numbers.Add(number);
            }

            return true;
        }

        /// <summary>Читает строку с клавиатуры.</summary>
        /// <returns>Введённая строка.</returns>
        /// <exception cref="EndOfStreamException">Ввод закончился.</exception>
        private static string ReadLine()
        {
            return Console.ReadLine() ?? throw new EndOfStreamException("Ввод с клавиатуры закончился.");
        }
    }
}
