using System;

namespace Lab6
{
    /// <summary>Книга: название, автор и год издания.</summary>
    public class Book
    {
        private readonly string _title;
        private readonly string _author;
        private readonly int _year;

        /// <summary>Создаёт книгу.</summary>
        /// <param name="title">Название.</param>
        /// <param name="author">Автор.</param>
        /// <param name="year">Год издания.</param>
        /// <exception cref="ArgumentException">Название или автор пустые.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Год меньше 1.</exception>
        public Book(string title, string author, int year)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Название не должно быть пустым.", nameof(title));
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                throw new ArgumentException("Автор не должен быть пустым.", nameof(author));
            }

            ArgumentOutOfRangeException.ThrowIfLessThan(year, 1);

            _title = title.Trim();
            _author = author.Trim();
            _year = year;
        }

        /// <summary>Название книги.</summary>
        public string Title
        {
            get
            {
                return _title;
            }
        }

        /// <summary>Автор книги.</summary>
        public string Author
        {
            get
            {
                return _author;
            }
        }

        /// <summary>Год издания.</summary>
        public int Year
        {
            get
            {
                return _year;
            }
        }

        /// <summary>Возвращает книгу в виде «Автор, «Название», год».</summary>
        /// <returns>Строковое представление книги.</returns>
        public override string ToString()
        {
            return $"{_author}, «{_title}», {_year}";
        }
    }
}
