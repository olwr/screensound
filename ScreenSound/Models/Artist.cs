namespace ScreenSound.Models;

public class Artist(string name)
{
    public string Name { get; } = name;
    public double Review => Math.Round(Reviews.Average(r => r.Score), 2);
    public List<Album> Albums { get; } = [];
    public List<Review> Reviews { get; } = [];

    public void AddAlbum(Album album) 
    { 
        Albums.Add(album);
    }

    public void AddReview(int review)
    {
        if (review is < 0 or > 10)
        {
            Console.WriteLine("Valor Inválido! O sistema aceita somente avaliações de 0 a 10");
            return;
        }
        
        Reviews.Add(new Review(review));
        Console.WriteLine($"A sua avaliação '{review}' para {this.Name} foi registrada com sucesso!");
    }

    public void ShowDiscography()
    {
        Console.WriteLine($"Discografia de {Name}");
        foreach (Album album in Albums)
        {
            Console.WriteLine($"Álbum: {album.Name} ({album.TotalDuration})");
        }
    }
}