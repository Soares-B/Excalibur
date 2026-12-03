namespace Excalibur.Models;

internal class Library : IDisposable
{
    private List<Media> Medias = new List<Media>();
    private Database database = new Database(@"Data\Storage.db");

    public Library()
    {
        Medias = database.GetAllMedias();
    }

    public void DisplayList()
    {
        if (Medias.Count > 0)
        {
            Console.WriteLine("-----------------------------------------------------------------");
            foreach(Media media in Medias)
            {
                Console.Write($"ID: {media.Id} - {media.Name}, lançado em {media.Year} é {media.Category}");
                switch(media.Category)
                {
                    case MediaCategory.Book:
                        if (media is Book book)
                        {
                            Console.Write($" ({book.Author})");
                        }
                        break;
                    case MediaCategory.Game:
                        if (media is Game game)
                        {
                            Console.Write($" ({game.Developer})");
                        }
                        break;
                }
                Console.WriteLine();
            }
            Console.WriteLine("-----------------------------------------------------------------");
        }
        else
        {
            Console.WriteLine("Nenhuma mídia na lista");
        }
        
    }

    public bool AddMedia(Media media)
    {
        if (media == null)
        {
            Console.WriteLine("Não foi possível adicionar a mídia");
            return false;
        }

        long id = database.AddMediaDB(media);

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

    public void Dispose()
    {
        database.Dispose();
    }

}