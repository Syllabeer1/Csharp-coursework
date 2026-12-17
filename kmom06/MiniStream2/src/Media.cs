namespace MiniStream2.src;

public abstract class Media : IMedia
{


    private string _title;

    private int _year;


    public Media(string title, int year) // konstruktor som initierar ett Media-objekt med titel och årtal.

    {
        this._title = title;
        this._year = year;

    }

    public virtual List<string> GetMediaInfo() // Virtuell metod som returnerar en ny lista med titel och år
    {
        return new List<string>
        {
            $"Titel: {this._title}",
            $"År: {this._year}"
        };
    }



    public string GetInformation() // Sätter ihop information från GetMediaInfo().
    {
        return string.Join(", ", GetMediaInfo());
    }

    public string Play() // Returnerar metoden PlayMedia som är abstract som i sin tur anropar relevant subklass PlayMedia()
    {
        return ($"Spelar upp {this._title}, {PlayMedia()}");
    }



    public virtual string ToFileFormat() // returnerar objektets titel och år.

    {
        return ($"{this._title};{this._year}");
    }

    protected abstract string PlayMedia();


    public static List<string> Prompts() // Statiskt metod som textetiketter för titel och år
    {
        return new List<string>
        {
            "Titel: ",
            "År: "
        };
    }


}
