using System;

namespace Lab6;

/// <summary>
/// Класс-заместитель для кота.
/// Подсчитывает количество мяуканий.
/// </summary>
public class CatProxy : IMeow
{
    private readonly Cat _cat;
    private int _meowCount;

    /// <summary>
    /// Количество мяуканий кота.
    /// </summary>
    public int MeowCount
    {
        get
        {
            return _meowCount;
        }
    }

    /// <summary>
    /// Создаёт заместителя для указанного кота.
    /// </summary>
    /// <param name="cat">Кот, за которым ведётся подсчёт.</param>
    public CatProxy(Cat cat)
    {
        if (cat == null)
        {
            throw new ArgumentNullException(nameof(cat));
        }

        _cat = cat;
        _meowCount = 0;
    }

    /// <summary>
    /// Вызывает мяуканье кота и увеличивает счётчик.
    /// </summary>
    public void Meow()
    {
        _cat.Meow();
        _meowCount++;
    }
}