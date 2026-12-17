namespace MiniStream.src;

public class Media : IMedia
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
        return new List <string>
        {
            $"Titel: {this._title}",
            $"År: {this._year}"
        };
    }




    public virtual string GetInformation() // Virtuell metod som klipper ihop information med titel och år från GetMediaInfo();

    {
        return string.Join(", ", GetMediaInfo());
    }

    public virtual string Play() // returnerar en interpolerad sträng med sträng och objektets titel.
    {
        return ($"Spelar upp {this._title}");
    }

    public virtual string ToFileFormat() // returnerar objektets titel och år.

    {
        return ($"{this._title};{this._year}");
    }

    public static List<string> Prompts() // Statiskt metod som textetiketter för titel och år
    {
        return new List<string>
        {
            "Titel: ",
            "År: "
        };
    }



    
}