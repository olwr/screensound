using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class RecordAlbums : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Registro de um álbum");
        string name = VerifyEmptyString("Digite o nome da banda ou artista: ");

        if (!VerifyIfInListOfArtists(listOfArtists, name)) return;
    
        string albumName = VerifyEmptyString("Digite o nome do álbum: ");
        string year = VerifyEmptyString("Digite o ano de lançamento: ");
        int yearInt = VerifyIfIsNumber(year);
        Album album = new Album(albumName, listOfArtists[name], yearInt);
        listOfArtists[name].AddAlbum(album);

        Console.WriteLine($"{album.Tag} foi registrado(a) com sucesso!");
        ReturnToMenu();
    }
}