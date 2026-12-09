namespace Lab6;

/// <summary>
/// Класс, описывающий книгу.
/// </summary>
public class Book
{
    /// <summary>
    /// Название книги.
    /// </summary>
    public string Title;

    /// <summary>
    /// Автор книги.
    /// </summary>
    public string Author;

    /// <summary>
    /// Год издания книги.
    /// </summary>
    public int Year;

    /// <summary>
    /// Создаёт объект книги.
    /// </summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Автор книги.</param>
    /// <param name="year">Год издания.</param>
    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }
}