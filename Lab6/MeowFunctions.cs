using System;
using System.Collections.Generic;

namespace Lab6
{
    /// <summary>Методы для работы с мяукающими объектами.</summary>
    public static class MeowFunctions
    {
        /// <summary>Вызывает мяуканье у каждого объекта набора.</summary>
        /// <param name="meowables">Набор мяукающих объектов.</param>
        /// <exception cref="ArgumentNullException">Набор не передан.</exception>
        /// <exception cref="ArgumentException">В наборе есть пустой элемент.</exception>
        public static void MeowAll(IEnumerable<IMeowable> meowables)
        {
            ArgumentNullException.ThrowIfNull(meowables);

            foreach (var meowable in meowables)
            {
                if (meowable == null)
                {
                    throw new ArgumentException("В наборе не должно быть пустых элементов.", nameof(meowables));
                }

                meowable.Meow();
            }
        }
    }
}
