using System;

namespace Lab6;

/// <summary>
/// Представляет обыкновенную дробь.
/// </summary>
public class Fraction : ICloneable
{
    private int _numerator; // числитель
    private int _denominator;  // знаменатель 

    /// <summary>
    /// Возвращает или задаёт числитель дроби.
    /// </summary>
    public int Numerator
    {
        get
        {
            return _numerator;
        }
        set { _numerator = value; }
    }

    /// <summary>
    /// Возвращает или задаёт знаменатель дроби.
    /// </summary>
    public int Denominator
    {
        get
        {
            return _denominator;
        }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentException
                    ("Знаменатель должен быть положительным.");
            }
            _denominator = value;
        }
    }

    /// <summary>
    /// Создаёт дробь с указанными числителем и знаменателем.
    /// </summary>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException
                ("Знаменатель не может быть равен нулю.");
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        _numerator = numerator;
        _denominator = denominator;
    }

    /// <summary>
    /// Возвращает строковое представление дроби.
    /// </summary>
    public override string ToString()
    {
        return $"{Numerator}/{Denominator}";
    }

    /// <summary>
    /// Сравнивает текущую дробь с другой по состоянию.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not Fraction other) return false;
        return Numerator == other.Numerator 
               && Denominator == other.Denominator;
    }

    /// <summary>
    /// Возвращает хеш-код дроби.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(Numerator, Denominator);
    }

    /// <summary>
    /// Создаёт копию дроби (клон).
    /// </summary>
    public object Clone()
    {
        return new Fraction(Numerator, Denominator);
    }

    public static Fraction operator +(Fraction first, 
        Fraction second)
    {
        int num = first.Numerator * second.Denominator +
                  second.Numerator * first.Denominator;
        int den = first.Denominator * second.Denominator;
        return new Fraction(num, den);
    }

    public static Fraction operator -(Fraction first, 
        Fraction second)
    {
        int num = first.Numerator * second.Denominator - 
                  second.Numerator * first.Denominator;
        int den = first.Denominator * second.Denominator;
        return new Fraction(num, den);
    }

    public static Fraction operator *(Fraction first,
        Fraction second)
    {
        int num = first.Numerator * second.Numerator;
        int den = first.Denominator * second.Denominator;
        return new Fraction(num, den);
    }

    public static Fraction operator /(Fraction first,
        Fraction second)
    {
        if (second.Numerator == 0) throw new DivideByZeroException
            ("Нельзя делить на нулевую дробь.");
        int num = first.Numerator * second.Denominator;
        int den = first.Denominator * second.Numerator;
        return new Fraction(num, den);
    }

    public static Fraction operator +(Fraction fraction, int number)
        => fraction + new Fraction(number, 1);
    public static Fraction operator +(int number, Fraction fraction)
        => new Fraction(number, 1) + fraction;
    public static Fraction operator -(Fraction fraction, int number)
        => fraction - new Fraction(number, 1);
    public static Fraction operator -(int number, Fraction fraction)
        => new Fraction(number, 1) - fraction;
    public static Fraction operator *(Fraction fraction, int number)
        => fraction * new Fraction(number, 1);
    public static Fraction operator *(int number, Fraction fraction)
        => new Fraction(number, 1) * fraction;
    public static Fraction operator /(Fraction fraction, int number)
        => fraction / new Fraction(number, 1);
    public static Fraction operator /(int number, Fraction fraction)
        => new Fraction(number, 1) / fraction;
}