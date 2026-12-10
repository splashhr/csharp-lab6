using System;
using System.Text;

namespace Lab6
{
    /// <summary>Кот с именем, который умеет мяукать.</summary>
    public class Cat : IMeowable
    {
        private readonly string _name;

        /// <summary>Создаёт кота.</summary>
        /// <param name="name">Имя кота.</param>
        /// <exception cref="ArgumentException">Имя пустое.</exception>
        public Cat(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Имя кота не должно быть пустым.", nameof(name));
            }

            _name = name.Trim();
        }

        /// <summary>Имя кота.</summary>
        public string Name
        {
            get
            {
                return _name;
            }
        }

        /// <summary>Выводит на экран «Имя: мяу!».</summary>
        public void Meow()
        {
            Meow(1);
        }

        /// <summary>Выводит на экран «Имя: мяу-мяу-…-мяу!», где «мяу» повторяется заданное число раз.</summary>
        /// <param name="count">Сколько раз мяукнуть.</param>
        /// <exception cref="ArgumentOutOfRangeException">Число меньше 1.</exception>
        public void Meow(int count)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(count, 1);

            var text = new StringBuilder("мяу");
            for (var index = 1; index < count; index++)
            {
                text.Append("-мяу");
            }

            Console.WriteLine($"{_name}: {text}!");
        }

        /// <summary>Возвращает кота в виде «кот: Имя».</summary>
        /// <returns>Строковое представление кота.</returns>
        public override string ToString()
        {
            return $"кот: {_name}";
        }
    }
}
