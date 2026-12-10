using System;

namespace Lab6
{
    /// <summary>
    /// Обёртка над мяукающим объектом, которая считает его мяуканья.
    /// Сам объект при этом не меняется.
    /// </summary>
    public class MeowCounter : IMeowable
    {
        private readonly IMeowable _target;
        private int _count;

        /// <summary>Создаёт счётчик для заданного объекта.</summary>
        /// <param name="target">Объект, мяуканья которого нужно считать.</param>
        /// <exception cref="ArgumentNullException">Объект не передан.</exception>
        public MeowCounter(IMeowable target)
        {
            ArgumentNullException.ThrowIfNull(target);
            _target = target;
            _count = 0;
        }

        /// <summary>Сколько раз объект мяукнул через этот счётчик.</summary>
        public int Count
        {
            get
            {
                return _count;
            }
        }

        /// <summary>Заставляет объект мяукнуть и увеличивает счётчик.</summary>
        public void Meow()
        {
            _target.Meow();
            _count++;
        }
    }
}
