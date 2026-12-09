using System;
using System.Collections.Generic;

namespace Lab6;

/// <summary>
/// Класс с методами калькулятора и выполнения заданий.
/// </summary>
internal static class Tasks
{
    /// <summary>
    /// Складывает два числа.
    /// </summary>
    public static int Addition(int a, int b) => a + b;

    /// <summary>
    /// Вычитает второе число из первого.
    /// </summary>
    public static int Subtraction(int a, int b) => a - b;

    /// <summary>
    /// Умножает два числа.
    /// </summary>
    public static int Multiplication(int a, int b) => a * b;

    /// <summary>
    /// Выполняет мат операцию с помощью переданного делегата.
    /// </summary>
    public static int Calculate(int a, int b, MathOperation op)
        => op(a, b);

    /// <summary>
    /// Демонстрирует работу делегатов и калькулятора (с вводом).
    /// </summary>
    public static void Task1(Checked check)
    {
        Console.WriteLine("Задание 1. Калькулятор");

        int a = check.ReadInt("Введите первое число:");
        int b = check.ReadInt("Введите второе число:");

        MathOperation add = Addition;
        MathOperation subtract = Subtraction;
        MathOperation multiply = Multiplication;

        Console.WriteLine("\nВызов делегатов:");
        Console.WriteLine($"{a} + {b} = {add(a, b)}");
        Console.WriteLine($"{a} - {b} = {subtract(a, b)}");
        Console.WriteLine($"{a} * {b} = {multiply(a, b)}");

        Console.WriteLine("\nВызов через метод Calculate:");
        Console.WriteLine($"{a} + {b} = " +
                          $"{Calculate(a, b, Addition)}");
        Console.WriteLine($"{a} - {b} = " +
                          $"{Calculate(a, b, Subtraction)}");
        Console.WriteLine($"{a} * {b} = " +
                          $"{Calculate(a, b, Multiplication)}");
    }
    
    /// <summary>
    /// Проверяет строки на палиндром и вычисляет сумму чётных элементов списка (с вводом).
    /// </summary>
    public static void Task2(Checked check)
    {
        Console.WriteLine("Задание 2. Методы расширения");

        string text = check.ReadString("Введите строку:");

        if (text.IsPalindrome())
        {
            Console.WriteLine("Строка является палиндромом.");
        }
        else
        {
            Console.WriteLine("Строка не является палиндромом.");
        }
        
        Console.WriteLine("\nВычисление суммы чётных элементов:");

        int count = check.NaturalReadInt
            ("Введите количество элементов списка:");
        List<int> numbers = new List<int>();

        for (int i = 0; i < count; i++)
        {
            int number = check.ReadInt("Введите элемент:");
            numbers.Add(number);
        }
        
        int sum = numbers.SumEven();

        Console.WriteLine("Исходный список:");
        foreach (int number in numbers)
            Console.Write(number + " ");

        Console.WriteLine();
        Console.WriteLine($"Сумма чётных элементов: {sum}");
    }
    
    /// <summary>
    /// Демонстрирует работу анонимных типов (данные зашиты в код по условию).
    /// </summary>
    public static void Task3()
    {
        Console.WriteLine("Задание 3. Анонимные типы");

        Book book = new Book("Мастер и Маргарита", 
            "Михаил Булгаков", 1967);

        var shortBook = new { book.Title, book.Author };

        Console.WriteLine($"Название: {shortBook.Title}");
        Console.WriteLine($"Автор: {shortBook.Author}");

        Console.WriteLine("\nСлучайные координаты:");

        Random random = new Random();
        var coordinates = new[]
        {
            new { X = random.Next(1, 101), Y = random.Next(1, 101) },
            new { X = random.Next(1, 101), Y = random.Next(1, 101) },
            new { X = random.Next(1, 101), Y = random.Next(1, 101) },
            new { X = random.Next(1, 101), Y = random.Next(1, 101) },
            new { X = random.Next(1, 101), Y = random.Next(1, 101) }
        };

        foreach (var point in coordinates)
            Console.WriteLine($"X = {point.X}, Y = {point.Y}");
    }
    
    /// <summary>
    /// Вызывает мяуканье у всех объектов из списка.
    /// </summary>
    private static void MeowAll(List<IMeow> meowers)
    {
        int i = 0;
        while (i < meowers.Count)
        {
            meowers[i].Meow();
            i++;
        }
    }

    /// <summary>
    /// Демонстрирует работу кота, интерфейса и паттерна Proxy (с вводом).
    /// </summary>
    public static void Task4(Checked check)
    {
        Console.WriteLine("Задание 4. Кот");

        Console.WriteLine("\nПункт 1:");
        string name1 = check.ReadName("Введите имя кота:");
        Cat barsik = new Cat(name1);
        
        Console.WriteLine(barsik);
        barsik.Meow();
        
        int meowCount = check.NaturalReadInt
            ("Сколько раз коту мяукнуть?");
        barsik.Meow(meowCount);

        Console.WriteLine("\nПункт 2:");
        string name2 = check.ReadName
            ("Введите имя второго кота:");
        string name3 = check.ReadName
            ("Введите имя третьего кота:");
        string toyName = check.ReadName
            ("Введите название игрушки:");

        Cat murzik = new Cat(name2);
        Cat pushok = new Cat(name3);
        MeowToy toy = new MeowToy(toyName);

        List<IMeow> meowers = new List<IMeow> { murzik, pushok, toy };
        MeowAll(meowers);

        Console.WriteLine("\nПункт 3:");
        string name4 = check.ReadName
            ("Введите имя кота для прокси:");
        Cat ryzhik = new Cat(name4);
        CatProxy catProxy = new CatProxy(ryzhik);

        List<IMeow> proxyMeowers = new List<IMeow> 
            { catProxy, catProxy, catProxy };
        MeowAll(proxyMeowers);

        Console.WriteLine($"Кот {ryzhik.Name} мяукнул" +
                          $" {catProxy.MeowCount} раза.");
    }
    
    /// <summary>
    /// Демонстрирует работу с дробями (с вводом).
    /// </summary>
    public static void Task5(Checked check)
    {
        Console.WriteLine("Задание 5. Дроби");

        Console.WriteLine("Ввод первой дроби:");
        int n1 = check.ReadInt("Введите числитель:");
        int d1 = check.ReadDenominator
            ("Введите знаменатель (не 0):");
        Fraction f1 = new Fraction(n1, d1);

        Console.WriteLine("\nВвод второй дроби:");
        int n2 = check.ReadInt("Введите числитель:");
        int d2 = check.ReadDenominator
            ("Введите знаменатель (не 0):");
        Fraction f2 = new Fraction(n2, d2);

        Console.WriteLine("\nВвод третьей дроби:");
        int n3 = check.ReadInt("Введите числитель:");
        int d3 = check.ReadDenominator
            ("Введите знаменатель (не 0):");
        Fraction f3 = new Fraction(n3, d3);

        Console.WriteLine("\nСозданные дроби:");
        Console.WriteLine($"f1 = {f1}");
        Console.WriteLine($"f2 = {f2}");
        Console.WriteLine($"f3 = {f3}");

        Console.WriteLine("\nОперации с дробями:");
        Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
        Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
        Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
        Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

        Console.WriteLine
            ("\nОперации дроби с целым числом (на примере f1):");
        int num = check.ReadInt
            ("Введите целое число для операций:");
        Console.WriteLine($"{f1} + {num} = {f1 + num}");
        Console.WriteLine($"{f1} - {num} = {f1 - num}");
        Console.WriteLine($"{f1} * {num} = {f1 * num}");
        Console.WriteLine($"{f1} / {num} = {f1 / num}");

        Console.WriteLine("\nВычисление выражения " +
                          "(f1 + f2) / f3 - 5:");
        Fraction result = (f1 + f2) / f3 - 5;
        Console.WriteLine($"Результат: {result}");

        Console.WriteLine("\nСравнение дробей (п. 5.2):");
        Console.WriteLine($"{f1}.Equals({f1}) = {f1.Equals(f1)}");
        Console.WriteLine($"{f1}.Equals({f2}) = {f1.Equals(f2)}");

        Console.WriteLine("\nКлонирование (п. 5.3):");
        Fraction copy = (Fraction)f1.Clone();
        Console.WriteLine($"Оригинал: {f1}");
        Console.WriteLine($"Клон: {copy}");
        Console.WriteLine($"Оригинал и клон — один объект? " +
                          $"{ReferenceEquals(f1, copy)}");

        Console.WriteLine("\nКэширующая дробь (п. 5.4):");
        CachedFraction cached = new CachedFraction(f1);
        Console.WriteLine($"{f1} = {cached.GetDecimalValue()}");

        int newNum = check.ReadInt("Введите новый " +
                                   "числитель для кэширующей дроби:");
        cached.SetNumerator(newNum);
        Console.WriteLine($"После SetNumerator({newNum}): " +
                          $"{cached.GetDecimalValue()}");

        int newDen = check.ReadDenominator
            ("Введите новый знаменатель для кэширующей дроби:");
        cached.SetDenominator(newDen);
        Console.WriteLine($"После SetDenominator({newDen}):" +
                          $" {cached.GetDecimalValue()}");
    }
}