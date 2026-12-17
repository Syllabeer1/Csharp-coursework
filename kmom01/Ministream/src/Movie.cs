
namespace MiniStream.src;

public class Movie : Video
{

    private int _numberOfSequels;

    public const string MEDIA_TYPE = "MOVIE";


    public Movie(string title, int year, string director, string genre, int numberOfSequels) : base (title, year, director, genre)
    {
        this._numberOfSequels = numberOfSequels;
    }


    public override string ToFileFormat()

    {
        return ($"MOVIE;{base.ToFileFormat().Replace("VIDEO;", "")};{this._numberOfSequels}");
    }

    public override List<string> GetMediaInfo()
    {
          
            List<string> mediaInfo = base.GetMediaInfo();

            mediaInfo.Add($"Antal uppföljare: {this._numberOfSequels}");

            return mediaInfo;
        
    }

    public static new List<string> Prompts()
    {
        List<string> prompts = Video.Prompts();

        prompts.Add("Antal uppföljare: ");


        return prompts;
    }


    
}