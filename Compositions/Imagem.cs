namespace Excalibur.Compositions;

public class Image
{
    public string? Path { get; set; } = "";
    public int? Width { get; set;}
    public int? Height { get; set; }

    public Image(string? path = "", int? width = null, int? height = null)
    {
        Path = path;
        Width = width;
        Height = height;
    }
}