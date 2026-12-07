namespace Excalibur.Models;
using System.IO;

public class Library : IDisposable
{
    private List<Media> Medias = new List<Media>();
    private Database database = new Database(GetDatabasePath());

    public Library()
    {
        Medias = database.GetAllMedias();
    }

    public IReadOnlyList<Media> AllMedias()
    {
        return Medias;
    }

    public bool AddMedia(Media media, string MediaPath)
    {
        if (media == null)
        {
            Console.WriteLine("Não foi possível adicionar a mídia");
            return false;
        }

        long id = database.AddMediaDB(media, MediaPath);

        if (id < 0)
        {
            return false;
        }

        media.InsertID(id);
        Medias.Add(media);
        return true;
    }

    public bool RemoveMedia(long id)
    {
        if (id <= 0)
        {
            Console.WriteLine("Mídia inexistente");
            return false;
        }

        bool deleted = database.RemoveMediaDB(id);
        if (deleted)
        {
            Medias.Remove(Medias.Find(media => media.Id == id));    
            
        }
        return true;
    }

    public bool ModifyInfo(long id, string column, string data)
    {
        if (id < 1)
        {
            Console.WriteLine("Mídia inexistente");
            return false;
        }

        int index = Medias.FindIndex(media => media.Id == id);

        if(index == -1)
        {
            return false;
        }

        Media mediaModified = Medias[index];

        if (!mediaModified.IsValidProperty(column))
        {
            return false;
        }
        
        if (string.IsNullOrWhiteSpace(data))
        {
            return false;    
        }

        if (column == "Year" && (!int.TryParse(data, out int year) || year <= 0))
        {
            return false;
        }


        bool modifiedDB = database.ModifyInfoDB(id, column, data);   

        if (!modifiedDB)
        {
            return false;   
        }

        return mediaModified.modifyInfo(mediaModified, column, data);
    }

    private static string GetDatabasePath()
{
    DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

    while (directory != null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "Excalibur.csproj")))
        {
            return Path.Combine(directory.FullName, "Data", "Storage.db");
        }

        directory = directory.Parent;
    }

    throw new DirectoryNotFoundException("Não foi possível encontrar a raiz do Excalibur.");
}
    
    public void Dispose()
    {
        database.Dispose();
    }

}