namespace MiniStream2.src;

public class Series : Video
{

    private int _numberOfSeasons;

    public const string MEDIA_TYPE = "SERIES";


    public Series(string title, int year, string director, string genre, int numberOfSeasons) : base(title, year, director, genre) // konstruktor för Series
    {
        this._numberOfSeasons = numberOfSeasons;
    }


    public override string ToFileFormat() // returnerar samma innehåll som i Video och lägger till _numberOfSeasons.

    {
        return ($"SERIES;{base.ToFileFormat().Replace("VIDEO;", "")};{this._numberOfSeasons}");
    }


    public override List<string> GetMediaInfo()
    {

        List<string> mediaInfo = base.GetMediaInfo();

        mediaInfo.Add($"Antal säsonger: {this._numberOfSeasons}");

        return mediaInfo;

    }

    protected override string PlayMedia()
    {

        return $"regisserat av {GetDirector()} inom genren {GetGenre()} med {this._numberOfSeasons} antal säsonger (serie)";

    }

    public static new List<string> Prompts() //  Statisk metod som textetiketter för titel och år och lägger till "Antal säsonger"
    {
        List<string> prompts = Video.Prompts();

        prompts.Add("Antal säsonger: ");


        return prompts;
    }



}
