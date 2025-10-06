namespace ScreenSound.Models;

public class Album(string name, Artist artist, int year, bool available = true) : Media(name, artist, available) 

{
    private int Year { get; } = year;
    public double TotalDuration => Tracks.Sum(m => m.Duration);
    public List<Song> Tracks { get; } = [];

    public void AddTrack(Song track)
    {
        Tracks.Add(track);
    }

    public void ShowTracklist()
    {
        Console.WriteLine($"Lista de músicas do álbum {Name}:\n");
        foreach (var track in Tracks)
        {
            Console.WriteLine($"Música: {track.Name}");
        }
        Console.WriteLine($"\nPara ouvir este álbum inteiro você precisa de {TotalDuration}");
    }
    
    public override void ShowTechnicalDetails()
    {
        string availability = Available ? "disponível" : "indisponível";
        
        Console.WriteLine($"Nome: {Name}");
        Console.WriteLine($"Artista(s): {Artist.Name}");
        Console.WriteLine($"Ano: {Year}");
        Console.WriteLine($"Disponibilidade: {availability}");
        Console.WriteLine();
    }
    
    public void SetAvailable(bool available)
    {
        this.Available = available;
    }
    
    public bool InAlbum(Media song)
    {
        bool contains = false;
        foreach (Song track in Tracks)
        {
            contains = track.Equals(song);

            if (contains)
            {
                break;
            }
        }
        return contains;
    }
}