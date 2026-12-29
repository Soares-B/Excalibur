namespace Excalibur.Models;

public class Book : Media
{
    public string? Author { get; private set; }

    public Book(string name, int year, string? coverPath = null, string? author = null, string? date = null)
        : base(name, year, MediaCategory.Book, date, coverPath)
    {
        Author = author;
    }

    public bool modifyInfo(string key, string value)
    {
        switch (key)
        {
            case "Author":
                {
                    Author = value;
                    return true;
                }
            default:
                return false;
        }
    }
}