using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class ShowArtistReview : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Consulta da avaliação de uma banda/artista");
    
        string name = VerifyEmptyString("Digite o nome da banda ou artista: ");
    
        if (!VerifyIfInListOfArtists(listOfArtists, name)) return;

        if (listOfArtists[name].Reviews.Count == 0)
        {
            Console.WriteLine($"{name} não tem avaliações registradas");
            ReturnToMenu();
            return;
        }
    
        Console.WriteLine($"A avaliação de {name} é: {listOfArtists[name].Review}".Replace(",", "."));
        ReturnToMenu();
    }
}