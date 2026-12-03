namespace Excalibur.Models;

internal class Book : Media
{
    public string? Author { get; private set; }

    public Book(string name, int year, string? author = null)
        : base(name, year, MediaCategory.Book)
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