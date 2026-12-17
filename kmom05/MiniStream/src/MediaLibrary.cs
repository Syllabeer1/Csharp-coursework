namespace MiniStream.src;
public class MediaLibrary
{
    private const char SEPARATOR = ';';

    private List<IMedia> _mediaList;
    private string _fileName;

    public MediaLibrary(string fileName) // konstruktur för Medialibrary, bestämmer filnamn och anropar Load();
    {
        this._mediaList = new List<IMedia>();
        this._fileName = fileName;
        this.Load();
    }

    public bool Add(List<string> mediaData) // Booleansk metod som avgör om Mediatypen är giltig eller ej, om giltig så läggs den till i _mediaList, annars händer returneras false.
    {
        IMedia? media = MediaFactory.CreateMedia(mediaData);
        bool addOk = false;

        if (media != null)
        {
            this._mediaList.Add(media);
            addOk = true;
        }
        
        return addOk;
    }

    public static List<string> MediaPrompts(string type) // Tar emot sträng type och returnerar MediaPrompt
    {
        return MediaFactory.MediaPrompts(type);
    }

    public bool Remove(int number) // tar bort numret ifall det är inom intervallet. returnerar true om det lyckas annars false.
    {
        bool removeOk = false;

        if (this.IsValidNumber(number))
        {
            this._mediaList.RemoveAt(number - 1);
            removeOk = true;
        }
        
        return removeOk;
    }

    public int GetCount()
    {
        return this._mediaList.Count;
    }

    public string GetAllInformation()
    {
        string result = "";

        for (int i = 0; i < this._mediaList.Count; i++)
        {
            result += $"{i + 1}. {this._mediaList[i].GetInformation()}{Environment.NewLine}";
        }
        
        return result;
    }

    public string Play(int number) // Spelar upp en specifikt mediatyp om numret är giltigt. Om gilitgt returnerar en textsträng
    {
        string playResult = "";

        if (this.IsValidNumber(number))
        {
            playResult = this._mediaList[number - 1].Play();
        }
        
        return playResult;
    }

    public bool Rate(int number, int rating) // Booleansk metod som, tillsammans med IsValidNumber, returnerar om betygssättningen lyckades.
    {
        bool rateOk = false;

        if (this.IsValidNumber(number) && this._mediaList[number - 1] is IRateable rateable)
        {
            rateOk = rateable.Rate(rating);
        }
        
        return rateOk;
    }

    private void Load() // Läser upp text från filobjekt, delar upp informationen och försöker lägga till varje mediaobjekt i biblioteket.
    {
        string[] lines = FileHandler.ReadFromFile(this._fileName);

        foreach (string line in lines)
        {
            this.Add(new List<string>(line.Split(SEPARATOR)));
        }
    }

    public void Save() // Skriver samtliga mediaobjekt från biblioteket och lägger till dem i fil.
    {
        string[] lines = new string[this._mediaList.Count];
        
        for (int i = 0; i < this._mediaList.Count; i++)
        {
            lines[i] = this._mediaList[i].ToFileFormat();
        }
        FileHandler.SaveToFile(this._fileName, lines);
    }

    private bool IsValidNumber(int number) // Om true om number är större och lika med 1 eller mindre eller lika med antal Mediaobjekt i biblioteket.
    {
        return number >= 1 && number <= this._mediaList.Count;
    }
}
