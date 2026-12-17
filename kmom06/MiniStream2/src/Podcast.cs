namespace MiniStream2.src;

public class Podcast : Media
{
    private string _host;

    private int _numberOfEpisodes;

    public const string MEDIA_TYPE = "PODCAST";

    public Podcast(string title, int year, string host, int numberOfEpisodes) : base(title, year) // Konstruktor för podcast
    {
        this._host = host;
        if (numberOfEpisodes < 0)
        {
            numberOfEpisodes = 0;
        }
        this._numberOfEpisodes = numberOfEpisodes;

    }

    public override List<string> GetMediaInfo()
    {

        List<string> mediaInfo = base.GetMediaInfo();

        mediaInfo.Add($"Programledare: {this._host}");
        mediaInfo.Add($"Antal avsnitt: {this._numberOfEpisodes}");

        return mediaInfo;

    }

    public int GetEpisodes()
    {
        return this._numberOfEpisodes;
    }

    protected override string PlayMedia()
    {
        
        return $"senaste avsnittet med {this._host} och {this._numberOfEpisodes} antal avsnitt (podd)";
    }

    public void AddNumberOfEpisodes(int number) // Metod för att lägga till antal avsnitt
    {
        if (number > 0 && number <= 8)
        {
            this._numberOfEpisodes += number;

        }
    }

    public override string ToFileFormat() // returnerar objektets titel och år, programledare samt antal avsnitt. Skriver över Videos filformat så det är anpassat till Podcast.

    {
        return ($"PODCAST;{base.ToFileFormat()};{this._host};{this._numberOfEpisodes}");
    }

    public static new List<string> Prompts() //  Statisk metod som textetiketter för titel och år och lägger till "Programledare" och "antal avsnitt."
    {
        List<string> prompts = Media.Prompts();

        prompts.Add("Programledare: ");
        prompts.Add("Antal avsnitt: ");

        return prompts;
    }



}
