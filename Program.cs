using System;

namespace Lab6;

/// <summary>
/// Главный класс программы.
/// </summary>
internal class Program
{
    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    private static void Main(string[] args)
    {
        Checked check = new Checked();
        
        Console.WriteLine("Введите номер задания:");

        int choice = check.ReadInt("Номер задания:");

        switch (choice)
        {
            case 1:
                Tasks.Task1(check);
                break;
            case 2:
                Tasks.Task2(check);
                break;
            case 3:
                Tasks.Task3();
                break;
            case 4:
                Tasks.Task4(check);
                break;
            case 5:
            {
                Tasks.Task5(check);
                break;
            }

            default:
                Console.WriteLine("Такого задания пока нет.");
                break;
        }
    }
}