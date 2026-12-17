using System;
using System.IO;
using System.Collections.Generic;

namespace MiniStream.src;

public static class FileHandler
{


    public static string[] ReadFromFile(string filePath) // Läser från fil, returnerar tom array om exception händer
    {
        try
        {
            return File.ReadAllLines(filePath);
        }
        catch (Exception)
        {
            return Array.Empty<string>();
        }
    }

    public static void SaveToFile(string filePath, string[] lines) // Sparar en array av strängar till en fil. Om undantag sker så skrivs ett felmeddelande ut
    {
        try
        {
     
            File.WriteAllLines(filePath, lines);
        }
        catch (Exception)
        {
            Console.WriteLine("Kunde inte spara filen.");
        }
    }

}



