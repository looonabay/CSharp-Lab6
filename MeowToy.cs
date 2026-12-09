using System;

namespace Lab6;

/// <summary>
/// Класс игрушки, которая умеет мяукать.
/// </summary>
public class MeowToy : IMeow
{
    private readonly string _name;

    /// <summary>
    /// Название игрушки.
    /// </summary>
    public string Name
    {
        get
        {
            return _name;
        }
    }

    /// <summary>
    /// Создаёт игрушку с указанным названием.
    /// </summary>
    /// <param name="name">Название игрушки.</param>
    public MeowToy(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException
                ("Название игрушки не может быть пустым.");
        }

        _name = name;
    }

    /// <summary>
    /// Выводит мяуканье игрушки.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{Name}: мяу!");
    }
}