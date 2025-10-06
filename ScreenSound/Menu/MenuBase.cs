using ScreenSound.Models;

namespace ScreenSound.Menu;

public abstract class MenuBase : IVerifications
{
    protected static string VerifyEmptyString(string label)
    {
        Console.Write(label);
        string name = Console.ReadLine()!.ToUpper();

        while (name == "")
        {
            Console.WriteLine("Ação inválida! Por favor, tente novamente.");
            Console.Write(label);
            name = Console.ReadLine()!.ToUpper();
        }

        return name;
    }

    protected static bool VerifyIfInListOfArtists(Dictionary<string, Artist> listOfArtists, string name)
    {
        if (listOfArtists.ContainsKey(name)) return true;
    
        Console.WriteLine($"{name} não está no cadastro de bandas/artistas do sistema");
        ReturnToMenu();
        return false;
    }

    protected static int VerifyIfIsNumber(string number)
    {
        int numberInt = int.TryParse(number, out numberInt) ? numberInt : 0;

        if (numberInt == 0)
        {
            Console.WriteLine("Ação inválida! Por favor, tente novamente.");
            string s = VerifyEmptyString("Insira um valor numérico: ");
            VerifyIfIsNumber(s);
        }
        
        return numberInt;
    }
    
    protected static void ShowTitleOperation(string title)
    {
        Console.Clear();
        int lettersQuant = title.Length;
        string asterisks = string.Empty.PadRight(lettersQuant, '*');
        Console.WriteLine(asterisks);
        Console.WriteLine(title);
        Console.WriteLine(asterisks + "\n");
    }
    
    protected static void ReturnToMenu()
    {
        Console.Write("Pressione qualquer tecla para sair");
        Console.ReadKey();
        Console.Clear();
        return;
    }
}