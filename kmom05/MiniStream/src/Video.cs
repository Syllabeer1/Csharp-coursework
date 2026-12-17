
namespace MiniStream.src;

public class Video : Media, IRateable
{
    private string _director;

    private string _genre;

    private int _rating;

    private const int MIN_RATING = 1;

    private const int MAX_RATING = 5;

    public Video(string title, int year, string director, string genre) : base (title, year) // Konstruktor för Video, basen är Media.
    {
        this._director = director;
        this._genre = genre;
        this._rating = 0;

     
    }

    public override List<string> GetMediaInfo()
    {
          
            List<string> mediaInfo = base.GetMediaInfo();

            mediaInfo.Add($"Regissör: {this._director}");
            mediaInfo.Add($"Genre: {this._genre}");

            return mediaInfo;
        
    }

    public override string Play() // Skriver ut interpolerad sträng med titel och regissör.
    {

        string title = base.GetMediaInfo()[0].Replace("Titel: ", "");

        return ($"Spelar upp {title}, regisserad av {this._director}.");
    }

    public override string ToFileFormat() // returnerar interpolerad sträng med titel, år, regissör, genre och betyg.

    {
        return ($"VIDEO;{base.ToFileFormat()};{this._director};{this._genre};{this._rating}");
    }

    public static new List<string> Prompts() // Lägger till etiketter att skriva in på i en lista, regissör osv. returnerar sedan denna lista.
    {
        List<string> prompts = Media.Prompts();

        prompts.Add("Regissör: ");
        prompts.Add("Genre: ");
        prompts.Add("Betyg (1-5, 0 om ej betygsatt): ");

        return prompts;
    }

    public int GetRating()
    {
        return this._rating;
        
    }

    protected bool IsValidRating(int rating) // returnerar true ifall betyget om det är inom intervallet (båda villkor måste uppfyllas).

    {
        return rating >= MIN_RATING && rating <= MAX_RATING;
    }

    public bool Rate(int rating) // Ifall IsValidRating avgör om betyget är giltigt, sätter betyget i objektet och returnerar true. annars false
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