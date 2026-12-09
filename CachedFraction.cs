using System;

namespace Lab6;

/// <summary>
/// Версия дроби, которая кэширует вычисление вещественного значения.
/// </summary>
public class CachedFraction : IFraction
{
    private readonly Fraction _fraction;
    private double? _cachedValue;

    /// <summary>
    /// Создаёт кэширующую дробь на основе обычной дроби.
    /// </summary>
    /// <param name="fraction">Исходная дробь.</param>
    public CachedFraction(Fraction fraction) 
    {
        _fraction = fraction ?? throw new ArgumentNullException
            (nameof(fraction));
    }

    /// <summary>
    /// Возвращает вещественное значение дроби (с кэшированием).
    /// </summary>
    /// <returns>Вещественное значение.</returns>
    public double GetDecimalValue()
    {
        if (_cachedValue == null)
        {
            _cachedValue = (double)_fraction.Numerator / 
                           _fraction.Denominator;
        }

        return _cachedValue.Value;
    }

    /// <summary>
    /// Устанавливает числитель и сбрасывает кэш.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public void SetNumerator(int numerator)
    {
        _fraction.Numerator = numerator;
        _cachedValue = null;
    }

    /// <summary>
    /// Устанавливает знаменатель и сбрасывает кэш.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public void SetDenominator(int denominator)
    {
        _fraction.Denominator = denominator;
        _cachedValue = null;
    }
}