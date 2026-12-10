using System;

namespace Lab6
{
    /// <summary>
    /// Обыкновенная дробь. Знаменатель всегда положительный, знак хранится в числителе.
    /// Арифметические операции возвращают новую сокращённую дробь и не меняют исходные.
    /// </summary>
    public class Fraction : ICloneable, IFraction
    {
        private int _numerator;
        private int _denominator;

        /// <summary>Создаёт дробь.</summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель, не равный нулю.</param>
        /// <exception cref="ArgumentOutOfRangeException">Знаменатель равен нулю.</exception>
        /// <exception cref="OverflowException">Дробь нельзя записать в типе <see cref="int"/>.</exception>
        public Fraction(int numerator, int denominator)
        {
            SetParts(numerator, denominator);
        }

        /// <summary>Числитель; может быть отрицательным.</summary>
        public int Numerator
        {
            get
            {
                return _numerator;
            }
        }

        /// <summary>Знаменатель; всегда положительный.</summary>
        public int Denominator
        {
            get
            {
                return _denominator;
            }
        }

        /// <summary>Складывает две дроби.</summary>
        /// <param name="left">Первое слагаемое.</param>
        /// <param name="right">Второе слагаемое.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator +(Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            var numerator = (long)left._numerator * right._denominator + (long)right._numerator * left._denominator;
            return CreateReduced(numerator, (long)left._denominator * right._denominator);
        }

        /// <summary>Прибавляет к дроби целое число.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator +(Fraction left, int right)
        {
            return left + new Fraction(right, 1);
        }

        /// <summary>Прибавляет к целому числу дробь.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator +(int left, Fraction right)
        {
            return new Fraction(left, 1) + right;
        }

        /// <summary>Вычитает из первой дроби вторую.</summary>
        /// <param name="left">Уменьшаемое.</param>
        /// <param name="right">Вычитаемое.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator -(Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            var numerator = (long)left._numerator * right._denominator - (long)right._numerator * left._denominator;
            return CreateReduced(numerator, (long)left._denominator * right._denominator);
        }

        /// <summary>Вычитает из дроби целое число.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator -(Fraction left, int right)
        {
            return left - new Fraction(right, 1);
        }

        /// <summary>Вычитает из целого числа дробь.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator -(int left, Fraction right)
        {
            return new Fraction(left, 1) - right;
        }

        /// <summary>Перемножает две дроби.</summary>
        /// <param name="left">Первый множитель.</param>
        /// <param name="right">Второй множитель.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator *(Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            var numerator = (long)left._numerator * right._numerator;
            return CreateReduced(numerator, (long)left._denominator * right._denominator);
        }

        /// <summary>Умножает дробь на целое число.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator *(Fraction left, int right)
        {
            return left * new Fraction(right, 1);
        }

        /// <summary>Умножает целое число на дробь.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        public static Fraction operator *(int left, Fraction right)
        {
            return new Fraction(left, 1) * right;
        }

        /// <summary>Делит первую дробь на вторую.</summary>
        /// <param name="left">Делимое.</param>
        /// <param name="right">Делитель.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        /// <exception cref="DivideByZeroException">Делитель равен нулю.</exception>
        public static Fraction operator /(Fraction left, Fraction right)
        {
            CheckOperands(left, right);
            if (right._numerator == 0)
            {
                throw new DivideByZeroException("Нельзя делить на нулевую дробь.");
            }

            var numerator = (long)left._numerator * right._denominator;
            return CreateReduced(numerator, (long)left._denominator * right._numerator);
        }

        /// <summary>Делит дробь на целое число.</summary>
        /// <param name="left">Дробь.</param>
        /// <param name="right">Целое число.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        /// <exception cref="DivideByZeroException">Число равно нулю.</exception>
        public static Fraction operator /(Fraction left, int right)
        {
            return left / new Fraction(right, 1);
        }

        /// <summary>Делит целое число на дробь.</summary>
        /// <param name="left">Целое число.</param>
        /// <param name="right">Дробь.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        /// <exception cref="DivideByZeroException">Дробь равна нулю.</exception>
        public static Fraction operator /(int left, Fraction right)
        {
            return new Fraction(left, 1) / right;
        }

        /// <summary>Возвращает значение дроби как вещественное число.</summary>
        /// <returns>Числитель, делённый на знаменатель.</returns>
        public virtual double GetValue()
        {
            return (double)_numerator / _denominator;
        }

        /// <summary>Задаёт новый числитель. Знаменатель не меняется.</summary>
        /// <param name="numerator">Новый числитель.</param>
        public virtual void SetNumerator(int numerator)
        {
            SetParts(numerator, _denominator);
        }

        /// <summary>Задаёт новый знаменатель. Если он отрицательный, знак переносится в числитель.</summary>
        /// <param name="denominator">Новый знаменатель, не равный нулю.</param>
        /// <exception cref="ArgumentOutOfRangeException">Знаменатель равен нулю.</exception>
        public virtual void SetDenominator(int denominator)
        {
            SetParts(_numerator, denominator);
        }

        /// <summary>Создаёт новую дробь с теми же числителем и знаменателем.</summary>
        /// <returns>Копия дроби.</returns>
        public virtual object Clone()
        {
            return new Fraction(_numerator, _denominator);
        }

        /// <summary>Сравнивает дроби: они равны, если у них одинаковые числители и знаменатели.</summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns><see langword="true"/>, если объект — дробь с тем же числителем и знаменателем.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not Fraction other)
            {
                return false;
            }

            return _numerator == other._numerator && _denominator == other._denominator;
        }

        /// <summary>Возвращает хеш-код, согласованный с <see cref="Equals(object?)"/>.</summary>
        /// <returns>Хеш-код дроби.</returns>
        public override int GetHashCode()
        {
            return HashCode.Combine(_numerator, _denominator);
        }

        /// <summary>Возвращает дробь в виде «числитель/знаменатель».</summary>
        /// <returns>Строковое представление дроби.</returns>
        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }

        /// <summary>Проверяет, что обе дроби переданы.</summary>
        /// <param name="left">Первая дробь.</param>
        /// <param name="right">Вторая дробь.</param>
        /// <exception cref="ArgumentNullException">Одна из дробей не передана.</exception>
        private static void CheckOperands(Fraction left, Fraction right)
        {
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
        }

        /// <summary>Создаёт дробь из результата операции и сокращает её.</summary>
        /// <param name="numerator">Числитель результата.</param>
        /// <param name="denominator">Знаменатель результата, не равный нулю.</param>
        /// <returns>Новая сокращённая дробь.</returns>
        /// <exception cref="OverflowException">Сокращённая дробь не помещается в <see cref="int"/>.</exception>
        private static Fraction CreateReduced(long numerator, long denominator)
        {
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            var divisor = GreatestCommonDivisor(Math.Abs(numerator), denominator);
            return new Fraction(checked((int)(numerator / divisor)), checked((int)(denominator / divisor)));
        }

        /// <summary>Находит наибольший общий делитель алгоритмом Евклида.</summary>
        /// <param name="first">Первое неотрицательное число.</param>
        /// <param name="second">Второе положительное число.</param>
        /// <returns>Наибольший общий делитель.</returns>
        private static long GreatestCommonDivisor(long first, long second)
        {
            long remainder;
            while (second != 0)
            {
                remainder = first % second;
                first = second;
                second = remainder;
            }

            return first;
        }

        /// <summary>Записывает числитель и знаменатель, переносит знак в числитель.</summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель, не равный нулю.</param>
        /// <exception cref="ArgumentOutOfRangeException">Знаменатель равен нулю.</exception>
        /// <exception cref="OverflowException">Смена знака выходит за пределы <see cref="int"/>.</exception>
        private void SetParts(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(denominator), "Знаменатель не должен быть равен нулю.");
            }

            if (denominator < 0)
            {
                numerator = checked(-numerator);
                denominator = checked(-denominator);
            }

            _numerator = numerator;
            _denominator = denominator;
        }
    }
}
