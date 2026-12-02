namespace Excalibur.Models;

internal class Media
{
    public string Name { get; private set; }
    public int Year { get; private set; }
    public MediaCategory Category { get; private set; }

    public Media(string name, int year, MediaCategory category)
    {
        Name = name;

        if (year > 0)
        {
            Year = year;
        }
        else
        {
            Year = 0;
        }

        Category = category;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{this.Name} é um {this.Category}, produzido em {this.Year}");
    }

    public void Rename(string newName)
    {
        bool invalidNewName = string.IsNullOrWhiteSpace(newName);

        if (!invalidNewName)
        {
            Name = newName;
        }
        else
        {
            Console.WriteLine("Insira um nome válido");
        }
    }
}