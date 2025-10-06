using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class RemoveArtists : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Remove uma banda/artista");
    
        string name = VerifyEmptyString("Digite o nome da banda ou artista: ");
        if (!VerifyIfInListOfArtists(listOfArtists, name)) return;
    
        listOfArtists.Remove(name);
        Console.WriteLine($"{name} foi removido(a) com sucesso!");
        ReturnToMenu();
    }
}