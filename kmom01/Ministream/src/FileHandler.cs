using System;
using System.IO;
using System.Collections.Generic;

namespace MiniStream.src;

public static class FileHandler
{


    public static string[] ReadFromFile(string filePath)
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

    public static void SaveToFile(string filePath, string[] lines)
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



