using System;
using System.IO;
using System.Collections.Generic;

namespace MiniStream2.src;

public static class FileHandler
{


    public static string[] ReadFromFile(string fileName) // Läser från fil, returnerar tom array om exception händer
    {
        try
        {
            return File.ReadAllLines(fileName);
        }
        catch (Exception)
        {
            return Array.Empty<string>();
        }
    }

    public static void SaveToFile(string fileName, string[] lines) // Sparar en array av strängar till en fil. Om undantag sker så skrivs ett felmeddelande ut
    {
        try
        {

            File.WriteAllLines(fileName, lines);
        }
        catch (Exception)
        {
            Console.WriteLine("Kunde inte spara filen.");
        }
    }

}



