namespace Excalibur.Models;

internal class Library
{
    private List<Media> Medias = new List<Media>();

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

    public bool AddMedia(Media media)
    {
        if (media == null)
        {
            Console.WriteLine("Não foi possível adicionar a mídia");
            return false;
        }

        Medias.Add(media);
        return true;
    }

}