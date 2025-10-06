using ScreenSound.Models;

namespace ScreenSound.Menu;

public class ShowAlbums : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Consulta de álbuns de uma banda/artista");
    
        string name = VerifyEmptyString("Digite o nome da banda ou artista: ");
        if (!VerifyIfInListOfArtists(listOfArtists, name)) return;

        if (listOfArtists.Count == 0)
        {
            Console.WriteLine("Não há bandas/artistas registrados.");
            ReturnToMenu();
            return;
        }

        if (listOfArtists[name].Albums.Count == 0)
        {
            Console.WriteLine($"{name} não possui álbuns registrados");
            ReturnToMenu();
            return;
        }
    
        listOfArtists[name].ShowDiscography();
        ReturnToMenu();
    }
}