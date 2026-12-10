namespace Lab6
{
    /// <summary>
    /// Дробь, которая запоминает вычисленное вещественное значение и пересчитывает его
    /// только после изменения числителя или знаменателя.
    /// </summary>
    public class CachedFraction : Fraction
    {
        private double _cachedValue;
        private bool _hasCachedValue;
        private int _calculationCount;

        /// <summary>Создаёт кэширующую дробь.</summary>
        /// <param name="numerator">Числитель.</param>
        /// <param name="denominator">Знаменатель, не равный нулю.</param>
        public CachedFraction(int numerator, int denominator)
            : base(numerator, denominator)
        {
            _cachedValue = 0;
            _hasCachedValue = false;
            _calculationCount = 0;
        }

        /// <summary>Сколько раз вещественное значение действительно вычислялось.</summary>
        public int CalculationCount
        {
            get
            {
                return _calculationCount;
            }
        }

        /// <summary>Возвращает вещественное значение; вычисляет его заново только после изменения дроби.</summary>
        /// <returns>Числитель, делённый на знаменатель.</returns>
        public override double GetValue()
        {
            if (!_hasCachedValue)
            {
                _cachedValue = base.GetValue();
                _hasCachedValue = true;
                _calculationCount++;
            }

            return _cachedValue;
        }

        /// <summary>Задаёт новый числитель и сбрасывает запомненное значение.</summary>
        /// <param name="numerator">Новый числитель.</param>
        public override void SetNumerator(int numerator)
        {
            base.SetNumerator(numerator);
            _hasCachedValue = false;
        }

        /// <summary>Задаёт новый знаменатель и сбрасывает запомненное значение.</summary>
        /// <param name="denominator">Новый знаменатель, не равный нулю.</param>
        public override void SetDenominator(int denominator)
        {
            base.SetDenominator(denominator);
            _hasCachedValue = false;
        }

        /// <summary>Создаёт новую кэширующую дробь с теми же числителем и знаменателем.</summary>
        /// <returns>Копия дроби.</returns>
        public override object Clone()
        {
            return new CachedFraction(Numerator, Denominator);
        }
    }
}
