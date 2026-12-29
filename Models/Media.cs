namespace Excalibur.Models;
using Excalibur.Compositions;

public class Media
{
    public string Name { get; private set; }
    public int Year { get; private set; }

    public DateTime DateTimeAdded {get; private set;}
    public long Id { get; private set;}
    public Cover Cover { get; private set; }
    public bool HasCover => !string.IsNullOrWhiteSpace(Cover.Path);
    public bool HasNoCover => !HasCover;
    public MediaCategory Category { get; private set; }

    public Media(string name, int year, MediaCategory category, string? date = null, string? coverPath = null)
    {
        Name = name;

        if (year <= 0)
        {
            Year = 0;
        } else
        {
            Year = year;
        }

        DateTimeAdded = DateTime.TryParse(date, out var dateparsed) ? dateparsed : DateTime.Now;

        Category = category;
        Cover = new Cover(coverPath);
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{this.Name} é um {this.Category}, produzido em {this.Year}");
    }

    public void InsertID(long id)
    {
        Id = id;
    }

    public bool modifyInfo(Media mediaModified, string key, string value)
    {
        if(key == "Name" || key == "Year" || key == "Category")
        {
            switch (key)
            {
                case "Name":
                    mediaModified.Name = value;
                    return true;

                case "Year":
                    if (!int.TryParse(value, out int year) || year <= 0)
                    {
                        return false;   
                    }

                    mediaModified.Year = year;
                    return true;

                case "Category":
                    foreach(MediaCategory category in Enum.GetValues<MediaCategory>())
                    {
                        if(category.ToString() == value)
                        {
                            mediaModified.Category = category;
                            return true;
                        }
                    }
                    return false;
            }
        }

        if (mediaModified is Book book)
        {
            bool modified = book.modifyInfo(key, value);
            return modified;
        }

        if (mediaModified is Game game)
        {
            bool modified = game.modifyInfo(key, value);
            return modified;
        }

        return false;

    }

    public bool IsValidProperty(string key)
    {
        switch (key)
        {
            case "Name":
            case "Year":
            case "Category":
                return true;
        }

        if (this is Book && key == "Author")
            return true;

        if (this is Game && key == "Developer")
            return true;

        return false;
    }
}