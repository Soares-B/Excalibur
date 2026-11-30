namespace Excalibur.Models;

internal class Media
{
    public string Name { get; private set; }
    public int Year { get; private set; }
    public MediaType Type { get; private set; }

    public Media(string name, int year, MediaType type)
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

        Type = type;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"{this.Name} é um {this.Type}, produzido em {this.Year}");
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