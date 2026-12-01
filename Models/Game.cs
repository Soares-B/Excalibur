namespace Excalibur.Models;

internal class Game : Media
{
    public string? Developer { get; set; }

    public Game(string name, int year, string developer)
        : base(name, year, MediaType.Game)
    {
        Developer = developer;
    }
}