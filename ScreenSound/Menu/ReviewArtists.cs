using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class ReviewArtists : MenuBase
{
    public static void Execute(Dictionary<string, Artist> listOfArtists)
    {
        ShowTitleOperation("Avaliação de uma banda/artista");
    
        string name = VerifyEmptyString("Digite o nome da banda ou artista: ");

        if (!VerifyIfInListOfArtists(listOfArtists, name)) return;
    
        Console.Write("Digite a nota de sua review: ");
        try
        {
            int review = int.Parse(Console.ReadLine()!);
            listOfArtists[name].AddReview(review);
            ReturnToMenu();
        }
        catch (Exception e)
        {
            Console.WriteLine("Valor Inválido! O sistema aceita somente avaliações de 0 a 10");
            ReturnToMenu();
        }
    
    }
}