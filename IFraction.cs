namespace Lab6;

/// <summary>
/// Интерфейс для работы с дробью.
/// Содержит методы получения вещественного значения,
/// установки числителя и установки знаменателя.
/// </summary>
public interface IFraction
{
    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    double GetDecimalValue();

    /// <summary>
    /// Устанавливает новый числитель.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(int numerator);

    /// <summary>
    /// Устанавливает новый знаменатель.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    void SetDenominator(int denominator);
}