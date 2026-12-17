namespace MiniStream.src;

public class Podcast : Media
{
    private string _host;

    private int _numberOfEpisodes;

    public const string MEDIA_TYPE = "PODCAST";

    public Podcast(string title, int year, string host, int numberOfEpisodes) : base(title, year)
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

    public override string Play()
    {

        string title = base.GetMediaInfo()[0].Replace("Titel: ", "");

        return ($"Spelar upp {title}, senaste avsnittet med {this._host}");
    }

    public override string ToFileFormat()

    {
        return ($"PODCAST;{base.ToFileFormat()};{this._host};{this._numberOfEpisodes}");
    }

    public static new List<string> Prompts()
    {
        List<string> prompts = Media.Prompts();

        prompts.Add("Programledare: ");
        prompts.Add("Antal avsnitt: ");

        return prompts;
    }


    
}