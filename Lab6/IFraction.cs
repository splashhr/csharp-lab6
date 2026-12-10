namespace Lab6
{
    /// <summary>Дробь, у которой можно узнать вещественное значение и поменять числитель и знаменатель.</summary>
    public interface IFraction
    {
        /// <summary>Возвращает значение дроби как вещественное число.</summary>
        /// <returns>Числитель, делённый на знаменатель.</returns>
        double GetValue();

        /// <summary>Задаёт новый числитель.</summary>
        /// <param name="numerator">Новый числитель.</param>
        void SetNumerator(int numerator);

        /// <summary>Задаёт новый знаменатель.</summary>
        /// <param name="denominator">Новый знаменатель, не равный нулю.</param>
        void SetDenominator(int denominator);
    }
}
