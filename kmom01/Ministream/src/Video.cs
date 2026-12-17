
namespace MiniStream.src;

public class Video : Media, IRateable
{
    private string _director;

    private string _genre;

    private int _rating = 0;

    private const int MIN_RATING = 1;

    private const int MAX_RATING = 5;

    public Video(string title, int year, string director, string genre) : base (title, year)
    {
        this._director = director;
        this._genre = genre;
     
    }

    public override List<string> GetMediaInfo()
    {
          
            List<string> mediaInfo = base.GetMediaInfo();

            mediaInfo.Add($"Regissör: {this._director}");
            mediaInfo.Add($"Genre: {this._genre}");

            return mediaInfo;
        
    }

    public override string Play()
    {

        string title = base.GetMediaInfo()[0].Replace("Titel: ", "");

        return ($"Spelar upp {title}, regisserad av {this._director}.");
    }

    public override string ToFileFormat()

    {
        return ($"VIDEO;{base.ToFileFormat()};{this._director};{this._genre};{this._rating}");
    }

    public static new List<string> Prompts()
    {
        List<string> prompts = Media.Prompts();

        prompts.Add("Regissör: ");
        prompts.Add("Genre: ");

        return prompts;
    }

    public int GetRating()
    {
        return this._rating;
        
    }

    protected bool IsValidRating(int rating)

    {
        return rating >= MIN_RATING && rating <= MAX_RATING;
    }

    public bool Rate(int rating)
    {
        if (IsValidRating(rating))
        {
            _rating = rating;
            return true;
            
        }

        else
        {

        return false;
        }



        
    }


    
}