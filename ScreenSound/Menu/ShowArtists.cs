using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class ShowArtists : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Consulta de bandas/artistas");

        if (listOfArtists.Count == 0)
        {
            Console.WriteLine("Não há bandas/artistas registrados.");
            ReturnToMenu();
            return;
        }
    
        foreach (var artist in listOfArtists.Keys)
        {
            Console.WriteLine($"Banda/Artista: {artist}");
        }

        ReturnToMenu();
    }
}