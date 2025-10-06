using ScreenSound.Models;

namespace ScreenSound.Menu;

public class Menu
{
    private readonly Dictionary<string, Artist> _listOfArtists = new Dictionary<string, Artist>();

    private static void ShowWelcomeMessage()
    {
        const string title = @"
█▀ █▀▀ █▀█ █▀▀ █▀▀ █▄░█   █▀ █▀█ █░█ █▄░█ █▀▄
▄█ █▄▄ █▀▄ ██▄ ██▄ █░▀█   ▄█ █▄█ █▄█ █░▀█ █▄▀";

        const string welcomeMessage = "\nWelcome to ScreenSound! \n";
        Console.WriteLine(title);
        Console.WriteLine(welcomeMessage);
    }

    public void ShowMenuOptions()
    {
        bool condition = true;
        while (condition)
        {
            ShowWelcomeMessage();
            Console.WriteLine("Digite 1 para registrar uma banda/artista");
            Console.WriteLine("Digite 2 para consultar todas as bandas/artistas");
            Console.WriteLine("Digite 3 para registrar um álbum");
            Console.WriteLine("Digite 4 para consultar todos os álbuns de uma banda/artista");
            Console.WriteLine("Digite 5 para avaliar uma banda/artista");
            Console.WriteLine("Digite 6 para exibir a avaliação de uma banda/artista");
            Console.WriteLine("Digite 7 para remover uma banda/artista");
            Console.WriteLine("Digite 0 para encerrar o programa");

            Console.Write("Digite sua opção: ");
            string option = Console.ReadLine()!;

            switch (option)
            {
                case "1":
                    RecordArtists.Execute(_listOfArtists);
                    break;
                case "2":
                    ShowArtists.Execute(_listOfArtists);
                    break;
                case "3":
                    RecordAlbums.Execute(_listOfArtists);
                    break;
                case "4":
                    ShowAlbums.Execute(_listOfArtists);
                    break;
                case "5":
                    ReviewArtists.Execute(_listOfArtists);
                    break;
                case "6":
                    ShowArtistReview.Execute(_listOfArtists);
                    break;
                case "7":
                    RemoveArtists.Execute(_listOfArtists);
                    break;
                case "0":
                    Console.WriteLine("Até logo!");
                    condition = false;
                    break;
                default:
                    Console.WriteLine("Opção inválida! Tente novamente");
                    Thread.Sleep(2000);
                    Console.Clear();
                    continue;
            }
        }
    }
}