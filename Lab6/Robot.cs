using System;

namespace Lab6
{
    /// <summary>Игрушечный робот, который умеет мяукать. Не является котом.</summary>
    public class Robot : IMeowable
    {
        private readonly string _model;

        /// <summary>Создаёт робота.</summary>
        /// <param name="model">Название модели.</param>
        /// <exception cref="ArgumentException">Название пустое.</exception>
        public Robot(string model)
        {
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Модель робота не должна быть пустой.", nameof(model));
            }

            _model = model.Trim();
        }

        /// <summary>Название модели робота.</summary>
        public string Model
        {
            get
            {
                return _model;
            }
        }

        /// <summary>Выводит на экран электронное «мяу».</summary>
        public void Meow()
        {
            Console.WriteLine($"Робот {_model}: МЯУ-01!");
        }

        /// <summary>Возвращает робота в виде «робот: Модель».</summary>
        /// <returns>Строковое представление робота.</returns>
        public override string ToString()
        {
            return $"робот: {_model}";
        }
    }
}
