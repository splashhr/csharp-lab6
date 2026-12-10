using System;

namespace Lab6
{
    /// <summary>Расширяющие методы для строк.</summary>
    public static class StringExtensions
    {
        private const int CaseOffset = 'а' - 'А';

        /// <summary>
        /// Проверяет, читается ли строка одинаково слева направо и справа налево.
        /// Регистр букв, пробелы и знаки препинания не учитываются.
        /// </summary>
        /// <param name="text">Проверяемая строка.</param>
        /// <returns><see langword="true"/>, если строка — палиндром.</returns>
        /// <exception cref="ArgumentNullException">Строка не передана.</exception>
        public static bool IsPalindrome(this string text)
        {
            ArgumentNullException.ThrowIfNull(text);

            var left = 0;
            var right = text.Length - 1;
            while (left < right)
            {
                if (!IsLetterOrDigit(text[left]))
                {
                    left++;
                    continue;
                }

                if (!IsLetterOrDigit(text[right]))
                {
                    right--;
                    continue;
                }

                if (ToLower(text[left]) != ToLower(text[right]))
                {
                    return false;
                }

                left++;
                right--;
            }

            return true;
        }

        /// <summary>Проверяет, является ли символ латинской или русской буквой либо цифрой.</summary>
        /// <param name="symbol">Проверяемый символ.</param>
        /// <returns><see langword="true"/>, если символ — буква или цифра.</returns>
        private static bool IsLetterOrDigit(char symbol)
        {
            return (symbol >= '0' && symbol <= '9')
                || (symbol >= 'a' && symbol <= 'z')
                || (symbol >= 'A' && symbol <= 'Z')
                || (symbol >= 'а' && symbol <= 'я')
                || (symbol >= 'А' && symbol <= 'Я')
                || symbol == 'ё'
                || symbol == 'Ё';
        }

        /// <summary>Переводит латинскую или русскую заглавную букву в строчную.</summary>
        /// <param name="symbol">Исходный символ.</param>
        /// <returns>Строчная буква или исходный символ, если это не заглавная буква.</returns>
        private static char ToLower(char symbol)
        {
            if (symbol >= 'A' && symbol <= 'Z')
            {
                return (char)(symbol + ('a' - 'A'));
            }

            if (symbol >= 'А' && symbol <= 'Я')
            {
                return (char)(symbol + CaseOffset);
            }

            if (symbol == 'Ё')
            {
                return 'ё';
            }

            return symbol;
        }
    }
}
