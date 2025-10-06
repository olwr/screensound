namespace ScreenSound.Models;

public abstract class Media
{
    public string Name { get; } 
    public Artist Artist { get; }
    public double Duration { get; }
    protected bool Available;
    public string Tag => $"{Name} - {Artist.Name}";

    protected Media(string name, Artist artist, double duration)
    {
        this.Name = name;
        this.Artist = artist;
        this.Duration = duration;
    }

    protected Media(string name, Artist artist, bool available)
    {
        this.Name = name;
        this.Artist = artist;
        this.Available = available;
    }
    
    public virtual void ShowTechnicalDetails()
    {
        string duration = Duration.ToString().Replace(",", ":");
        string availability = Available ? "disponível" : "indisponível";
        
        Console.WriteLine($"Nome: {Name}");
        Console.WriteLine($"Artista(s): {Artist.Name}");
        Console.WriteLine($"Duração: {duration} min");
        Console.WriteLine($"Disponibilidade: {availability}");
        Console.WriteLine();
    }

    public bool GetAvailable()
    {
        return this.Available;
    }
}