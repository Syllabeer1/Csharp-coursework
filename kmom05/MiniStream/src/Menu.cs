namespace MiniStream.src;

public static class Menu
{
    private const string NOT_RATED = "0";
    private static MediaLibrary? _library;

    public static void Run(MediaLibrary library) // Tar emot mediabiblioteket och kör menynloopen för användaren.
    {
        bool running = true;
        _library = library;

        while (running)
        {
            PrintMenu();
            Console.WriteLine("Välj: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    ShowAll();
                    break;
                case "2":
                    AddMedia();
                    break;
                case "3":
                    RemoveMedia();
                    break;
                case "4":
                    PlayMedia();
                    break;
                case "5":
                    RateMedia();
                    break;
                case "e":
                    running = false;
                    _library.Save();
                    break;
                default:
                    Console.WriteLine("Ogiltigt val, försök igen.");
                    break;
            }
        }
    }

    private static void PrintMenu() // Metod som printar ut menyn.
    {
        Console.WriteLine("\n===== MiniStream =====");
        Console.WriteLine("1 - Visa all media");
        Console.WriteLine("2 - Lägg till media");
        Console.WriteLine("3 - Ta bort media");
        Console.WriteLine("4 - Spela upp media");
        Console.WriteLine("5 - Betygsätt media");
        Console.WriteLine("e - Avsluta programmet");
    }

    private static void ShowAll() // Visar all media som för nuvarande finns i biblioteket.
    {
        if ( _library != null && _library.GetCount() != 0)
        {
            Console.Write("\n" + _library.GetAllInformation());            
        }
        else
        {
            Console.WriteLine("Det finns inga media i biblioteket.");
        }
    }

    private static void AddMedia() // Om giltig mediatyp, lägger till media, annars felmeddelande.
    {
        string type = ReadMediaType();

        if (type == "")
        {
            Console.WriteLine("Ogiltig typ.");
        }
        else
        {
            List<string> mediaData = ReadMediaData(type);
            if (_library != null && _library.Add(mediaData))
            {
                Console.WriteLine($"{mediaData[1]} har lagts till.");
            }
            else
            {
                Console.WriteLine("Mediet kunde inte läggas till.");
            }
        }
    }

    private static string ReadMediaType() // Läser in vilket mediatyp som användaren matar in.
    {
        string mediaType = "";

        Console.WriteLine("1 - Film");
        Console.WriteLine("2 - Serie");
        Console.WriteLine("3 - Podd");
        Console.WriteLine("Välj typ: ");
        string choice = Console.ReadLine() ?? "";
        switch (choice)
        {
            case "1":
                mediaType = "MOVIE";
                break;
            case "2":
                mediaType = "SERIES";
                break;
            case "3":
                mediaType = "PODCAST";
                break;
        }

        return mediaType;
    }

    private static List<string> ReadMediaData(string type) // Hämtar rätt inmatningspromptar utifrån medietypen, samlar in användarens svar och returnerar informationen i en lista.
    {
        List<string> mediaData = new List<string>();
        List<string> mediaPrompts = new List<string>();

        if (_library != null)
        {
            mediaPrompts = MediaLibrary.MediaPrompts(type);
        }

        mediaData.Add(type);
        foreach (string prompt in mediaPrompts)
        {
            Console.WriteLine(prompt);
            mediaData.Add(Console.ReadLine() ?? "");
        }
        
        return mediaData;
    }

    private static void RemoveMedia() // Om mediet är giltigt som användaren matar in så tas den bort.
    {
        if (_library != null && _library.GetCount() != 0)
        {
            ShowAll();
            int number = ReadInt("Nummer att ta bort: ");
            bool removeOk = _library.Remove(number);
            if ( removeOk )
            {
                Console.WriteLine("Mediet har tagits bort.");                
            }
            else
            {
                Console.WriteLine("Det finns inget media med det numret.");
            }
        }
        else
        {
            Console.WriteLine("Det finns inga media i biblioteket.");
        }
    }

    private static void PlayMedia() // Spelar upp medie och skriver ut text + mediets titel om det är giltigt. 
    {
        string result = "Det finns inget media med det numret.";

        if (_library != null && _library.GetCount() != 0)
        {
            ShowAll();
            int number = ReadInt("Nummer att spela upp: ");
            result = _library.Play(number);
        }
        Console.WriteLine(result);
    }

    private static void RateMedia() // Metod som kontrollerar att användaren betyg är giltigt och skriver in det om det är så.
    {
        string result = "Ogiltigt nummer eller betyg, eller så kan mediet inte betygsättas.";

        if (_library != null && _library.GetCount() != 0)
        {
            ShowAll();
            int number = ReadInt("Nummer att betygsätta: ");
            int rating = ReadInt("Betyg (1-5): ");
            if ( _library.Rate(number, rating) )
            {
                result = "Betyget har sparats.";
            }
        }
        else
        {
            result = "Det finns inga media i biblioteket.";
        }
        Console.WriteLine(result);
    }

    private static int ReadInt(string prompt) // Metod som tar emot en sträng, om det är möjligt att göra om till heltal så gör den detta och returnerar sedan detta numret.
    {
        bool inputOk = false;
        int number = 0;

        while (!inputOk)
        {
            Console.WriteLine(prompt);
            string input = Console.ReadLine() ?? "";
            if (int.TryParse(input, out number))
            {
                inputOk = true;
            }
            else
            {
                Console.WriteLine("Du måste skriva ett heltal.");
            }
        }

        return number;
    }
}
