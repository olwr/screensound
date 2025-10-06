using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class RecordArtists : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Registro de uma banda/artista");
        string name = VerifyEmptyString("Digite o nome da banda ou artista: ");

        listOfArtists.Add(name, new Artist(name));

        Console.WriteLine($"{name} foi registrado(a) com sucesso!");
        ReturnToMenu();
    }
}