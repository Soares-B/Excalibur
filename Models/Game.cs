namespace Excalibur.Models;

internal class Game : Media
{
    public string? Developer { get; private set; }

    public Game(string name, int year, string? developer = null)
        : base(name, year, MediaCategory.Game)
    {
        Developer = developer;
    }

    public bool modifyInfo( string key, string value)
    {
        switch (key)
        {
            case "Developer":
                {
                    Developer = value;
                    return true;
                }
            default:
                return false;
        }
    }
}