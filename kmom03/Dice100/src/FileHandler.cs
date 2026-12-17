using System;
using System.IO;
using System.Collections.Generic;

namespace Dice100.src;

public static class FileHandler
{
    private const string FILE_NAME = "toplist.txt";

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
            if (File.Exists(filePath))
            {
                File.AppendAllLines(filePath, lines);
            }
            else
            {
                File.WriteAllLines(filePath, lines);
            }
        }
        catch (Exception)
        {
            Console.WriteLine("Kunde inte spara filen.");
        }
    }

    public static void SaveToFile(Player player, int sides)
    {
    
        string line = $"{player.GetNoOfRounds()},{player.GetPlayerName()},{player.GetScore()},{sides}";
        File.AppendAllText(FILE_NAME, line + Environment.NewLine);
    }

    public static List<string> LoadFromFile()
    {
        return new List<string>(ReadFromFile(FILE_NAME));
    }

    private static int GetNumber(string inputStr)
    {
        return int.Parse(inputStr.Split(',')[0]);
    }

    private static int CompareStrings(string no1, string no2)
    {
    int result = 0;
    int number1 = GetNumber(no1);
    int number2 = GetNumber(no2);

    if (number1 < number2)
        {
            result = -1;
        }
    else if (number1 > number2)
        {
            result = 1;
        }

    return result;
    }

    public static List<string> GetTopList()
    {
        List<string> results = LoadFromFile();

        results.Sort(CompareStrings);
        
        return results;
    }
}

