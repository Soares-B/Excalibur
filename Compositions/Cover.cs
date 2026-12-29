namespace Excalibur.Compositions;

using SixLabors.ImageSharp;

public class Cover
{
    public string? Path { get; set; } = "";
    public int? Width { get; set; }
    public int? Height { get; set; }

    public Cover(string? path = null, int? width = null, int? height = null)
    {
        Path = path;

        if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
        {
            using var bitmap = Image.Load(path);

            Width = bitmap.Width;
            Height = bitmap.Height;
        }
        else
        {
            Width = width;
            Height = height;
        }

    }
}