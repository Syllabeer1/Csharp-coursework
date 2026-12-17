namespace MenuApp2.src;


public class Helpers
{
    private static string[] sweWeekdays = new string[]
    {
        "måndag",
        "tisdag",
        "onsdag",
        "torsdag",
        "fredag",
        "lördag",
        "söndag",
    };

    public static void GetTerminalReady(string title)
    {
        Console.Clear();
        Console.Title = title;

    }

    public static int GetRandomNumberFrom10To20()
    {
        Random random = new Random();
        return random.Next(10, 21);

    }

    public static int ReadIntFromTerminal(string info)
    {
        Console.WriteLine("\n" + info);
        string input = Console.ReadLine() ?? "1";

        return int.Parse(input);
    }

    public static string CheckIfAdult(int age)
    {
        if (age < 18)
        {
            return "Du är inte myndig";
        }
        else
        {
            return "Du är myndig!";
        }
    }

    public static void PrintDateAndTime()
    {
        DateTime presentTime = DateTime.Now;
        Console.WriteLine("\n Just nu: " + presentTime.ToString());

        Console.WriteLine("\n Enligt ISO 8601: " + presentTime.ToString("yyyy-MM-dd"));

        Console.WriteLine("\n Tiden: " + presentTime.ToString("HH:mm:ss"));

        DateTime newTime = new DateTime(2010, 10, 23);
        int dayNo = (int)newTime.DayOfWeek;
        Console.WriteLine("\n Veckodag 2010-10-23: " + sweWeekdays[dayNo]);

        newTime = newTime.AddYears(2);
        newTime = newTime.AddMonths(1);
        newTime = newTime.AddDays(7);
        dayNo = (int)newTime.DayOfWeek;
        Console.WriteLine("\n Veckodag 2012-11-30: " + sweWeekdays[dayNo].ToString());

        TimeSpan diff = presentTime - newTime;
        Console.WriteLine("\n TimeSpan: " + diff.Days.ToString() + " dagar");

        List<string> dayAsList = sweweekdays.ToList();
        PrintDays(dayAsList);




    }

    private static void PrintDays(List<string> dayList)
    {
        Console.WriteLine("\n Veckodagarna på svenska: (lista)");
        foreach (string day in dayList)
        {
            Console.WriteLine(day);
        }
    }

}




    /* private static void PrintDays() // Array och sträng istället för lista för att printa dagarna
    {
        Console.WriteLine("\n Veckodagarna på svenska: (sträng)");
        Console.WriteLine(string.Join(", ", Helpers.sweWeekdays));

        Console.WriteLine("\n Veckodagarna på svenska: (array)");
        foreach (string day in Helpers.sweWeekdays)
        {
            Console.WriteLine(day);
        }
    }



}
*/
