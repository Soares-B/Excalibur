namespace Excalibur.Models;

internal class Book : Media
{
    public string? Author { get; set; }

    public Book(string name, int year, string? author = null)
        : base(name, year, MediaType.Book)
    {
        Author = author;
    }
}