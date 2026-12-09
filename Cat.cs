using System;

namespace Lab6;

/// <summary>
/// Класс, описывающий кота.
/// </summary>
public class Cat : IMeow
{
    private readonly string _name;

    /// <summary>
    /// Имя кота.
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
    }

    /// <summary>
    /// Создаёт кота с указанным именем.
    /// </summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException
                ("Имя кота не может быть пустым.");
        }

        _name = name;
    }

    /// <summary>
    /// Возвращает строковое представление кота.
    /// </summary>
    /// <returns>Строка с именем кота.</returns>
    public override string ToString()
    {
        return $"кот: {Name}";
    }

    /// <summary>
    /// Выводит одно мяуканье кота.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }

    /// <summary>
    /// Выводит указанное количество мяуканий кота.
    /// </summary>
    /// <param name="count">Количество мяуканий.</param>
    public void Meow(int count)
    {
        if (count <= 0)
        {
            throw new ArgumentException
                ("Количество мяуканий должно быть положительным.");
        }

        string meows = "мяу";
        int i = 1;

        while (i < count)
        {
            meows += "-мяу";
            i++;
        }

        Console.WriteLine($"{Name}: {meows}!");
    }
}