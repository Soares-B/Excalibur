namespace Excalibur.Models;

using System.Data;
using System.IO;

public class Library : IDisposable
{
    private List<Media> Medias = new();
    private Database database = new Database(GetDatabasePath());

    public Library()
    {
        Medias = database.GetAllMedias();
    }

    public IReadOnlyList<Media> AllMedias() => Medias;

    public IReadOnlyList<Media> RefreshMedias() => Medias = database.GetAllMedias();

    public IReadOnlyList<Media> QuerySearch(string query)
    {
        var MediasQueried = Medias
        .Where(m => m.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
        .OrderBy(m => m.Name)
        .ToList();
        
        return MediasQueried;
    }

    public bool AddMedia(Media media, string MediaPath)
    {
        if (media == null || string.IsNullOrWhiteSpace(MediaPath) || !File.Exists(MediaPath))
            return false;

        long id = database.AddMediaDB(media, MediaPath);
        if (id < 0)
            return false;

        media.InsertID(id);
        Medias.Add(media);
        return true;
    }

    public bool RemoveMedia(long id)
    {
        if (id <= 0)
            return false;

        bool deleted = database.RemoveMediaDB(id);
        if (!deleted)
            return false;

        Media? media = Medias.Find(item => item.Id == id);
        if (media != null)
            Medias.Remove(media);

        return true;
    }

    public bool ModifyInfo(long id, string column, string data)
    {
        if (id < 1)
            return false;

        int index = Medias.FindIndex(media => media.Id == id);
        if (index == -1)
            return false;

        Media mediaModified = Medias[index];
        if (!mediaModified.IsValidProperty(column) || string.IsNullOrWhiteSpace(data))
            return false;

        if (column == "Year" && (!int.TryParse(data, out int year) || year <= 0))
            return false;

        bool modifiedDB = database.ModifyInfoDB(id, column, data);
        if (!modifiedDB)
            return false;

        return mediaModified.modifyInfo(mediaModified, column, data);
    }

    private static string GetDatabasePath()
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "Excalibur.csproj")))
                return Path.Combine(directory.FullName, "Data", "Storage.db");

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Não foi possível encontrar a raiz do Excalibur.");
    }

    public Dictionary<string, string> GetConfig()
    {
        Dictionary<string, string> config = database.ConfigInfo();
        return config;
    }

    public bool ConfigChange(string setting, string value)
    {
        bool changed = database.ConfigChange(setting, value);

        return changed;
    }
    
    public void Dispose() => database.Dispose();
}
