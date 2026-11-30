namespace Excalibur.Models;

internal class Book : Media
{
    public string Author { get; set; }

    public Book(string name, int year, string author)
        : base(name, year, MediaType.Book)
    {
        Author = author;
    }
}