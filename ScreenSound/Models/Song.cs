namespace ScreenSound.Models;

public class Song(string name, Artist artist, double duration) : Media(name, artist, duration)
{
    public void SetAvailable(Album album)
    {
        
        if (album.InAlbum(this) && album.GetAvailable())
        {
            this.Available = true;
        }
        else
        {
            this.Available = false;
        }
    }
}