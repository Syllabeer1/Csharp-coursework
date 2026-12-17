namespace MiniStream.src;

public class Podcast : Media
{
    private string _host;

    private int _numberOfEpisodes;

    public const string MEDIA_TYPE = "PODCAST";

    public Podcast(string title, int year, string host, int numberOfEpisodes) : base(title, year) // Konstruktor för podcast
    {
        this._host = host;
        this._numberOfEpisodes = numberOfEpisodes;
        
    }

    public override List<string> GetMediaInfo() 
    {
          
            List<string> mediaInfo = base.GetMediaInfo();

            mediaInfo.Add($"Programledare: {this._host}");
            mediaInfo.Add($"Antal avsnitt: {this._numberOfEpisodes}");

            return mediaInfo;
        
    }


    public override string Play() // Spelar upp ett podavsnitt. returnerar interpolerad sträng.
    {

        string title = base.GetMediaInfo()[0].Replace("Titel: ", "");

        return ($"Spelar upp {title}, senaste avsnittet med {this._host}");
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