namespace MiniStream.src;

public class Media : IMedia
{

    private string _title;

    private int _year; 

    public Media(string title, int year)

    {
        this._title = title;
        this._year = year;
        
    }

    public virtual List<string> GetMediaInfo()
    {
        return new List <string>
        {
            $"Titel: {this._title}",
            $"År: {this._year}"
        };
    }


    public virtual string GetInformation()

    {
        return string.Join(", ", GetMediaInfo());
    }

    public virtual string Play()
    {
        return ($"Spelar upp {this._title}");
    }

    public virtual string ToFileFormat()

    {
        return ($"{this._title};{this._year}");
    }

    public static List<string> Prompts()
    {
        return new List<string>
        {
            "Titel: ",
            "År: "
        };
    }



    
}