using System;
using System.Collections.Generic;

namespace Lab6;

/// <summary>
/// Класс с методами расширения
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Проверяет является ли строка палиндромом.
    /// </summary>
    /// <param name="text">Строка для проверки.</param>
    /// <returns>True, если строка является палиндромом, иначе False.</returns>
    public static bool IsPalindrome(this string text)
    {
        if (text == null)
        {
            return false;
        }

        int left = 0;
        int right = text.Length - 1;

        while (left < right)
        {
            if (text[left] != text[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }

    /// <summary>
    /// Вычисляет сумму чётных элементов списка.
    /// </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма чётных элементов.</returns>
    public static int SumEven(this List<int> numbers)
    {
        int sum = 0;

        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        return sum;
    }
}