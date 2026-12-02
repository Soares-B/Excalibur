namespace Excalibur.Models;

internal class Library
{
    private List<Media> Medias = new List<Media>();
    private Database database = new Database(@"Data\Storage.db");

    public Library()
    {
        Medias = database.GetAllMedias();

        foreach(Media media in Medias)
        {
            Console.WriteLine($"{media.Name}, {media.Year}, {media.Category}");
        }
    }

    public void DisplayList()
    {
        if (Medias.Count > 0)
        {
            Console.WriteLine("-----------------------------------------------------------------");
            foreach(Media media in Medias)
            {
                Console.WriteLine($"- {media.Name}, {media.Year}");
            }
            Console.WriteLine("-----------------------------------------------------------------");
        }
        else
        {
            Console.WriteLine("Nenhuma mídia na lista");
        }
        
    }

    public bool AddMedia(Media media, string? tableName = "Medias")
    {
        if (media == null)
        {
            Console.WriteLine("Não foi possível adicionar a mídia");
            return false;
        }

        database.AddMediaDB(media);
        Medias.Add(media);
        return true;
    }

}