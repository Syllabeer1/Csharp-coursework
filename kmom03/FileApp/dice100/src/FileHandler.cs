using System;
using System.IO;
using System.Collections.Generic;

namespace Dice100.src;

public static class FileHandler
{
    private const string FILE_NAME = "toplist.txt";


    public static void SaveToFile(Player player, int sides)
    {
        string line = $"{player.GetNoofRounds()},{player.GetPlayerName()},{player.GetScore()},{sides}";

        File.AppendAllText(FILE_NAME, line + Environment.NewLine);
    }

    public static List<string> LoadFromFile()
    {
        if (File.Exists(FILE_NAME))
        {
            return new List<string>(File.ReadAllLines(FILE_NAME));
        }
        return new List<string>();
    }
}

