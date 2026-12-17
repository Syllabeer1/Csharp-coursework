
using System;
using Dice100.src;

public class Program

{
    public static void Main(string[] args)
    {
        Menu menu = new Menu();

        string choice = "";

        while (choice != "3")
        {
            menu.PrintMenu();
            Console.WriteLine("\nDitt val: ");
            choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                StartGame();
                break;
                case "2":
                menu.PrintRules();
                    break;
                case "3":
                    Console.WriteLine("\nDu har valt att avsluta! Hej då!");
                    break;
                default:
                    Console.WriteLine("Ogiltigt menyval");
                    break;
            }
        }





        
    }

    private static void StartGame()
    {
        Console.Clear();
        int nrOfPlayers = 0;

        while (nrOfPlayers <= 0)

        {
            Console.WriteLine("\nHur många spelare är ni?");
            try
            {
                nrOfPlayers = int.Parse(Console.ReadLine() ?? "");
                
                if (nrOfPlayers <= 0)
                {
                    Console.WriteLine("Du måste ange ett antal större än 0!");
                }        
        }
        catch (FormatException)
        {
            Console.WriteLine("Du måste skriva in ett heltal!");
        }

        }


        List<Player> players = new List<Player>();

        for (int i = 1; i <= nrOfPlayers; i++)

        {
            Console.WriteLine($"Vad heter spelare nr {i}?");
            string playerName = Console.ReadLine() ?? "";
            Player player = new Player($"{playerName}");
            players.Add(player);

     
        }

        Console.WriteLine("\n Hur många sidor har din tärning?");
        int noOfSides = int.Parse(Console.ReadLine());

        bool gameActive = true;
     
        
        while (gameActive)
        {
            for (int i = 0; i < players.Count; i++)
            { 

                int roundScore = 0;
                bool roundActive = true;

                while (roundActive)
                {
                    bool rolledOne = false;
                

                    Die[] dices = new Die[5];

                    for (int j = 0; j < dices.Length; j++)
                    {
                        dices[j] = new Die(noOfSides);
                        dices[j].Roll();
                    }

                    for (int j = 0; j < dices.Length; j++)
                    {
                        int diceValue = dices[j].GetValue();

                        AsciiArt.PrintDie(diceValue);

                        if (diceValue == 1)
                        {
                            rolledOne = true;
                            roundScore = 0;
                            break;
                        }
                        else
                        {
                            roundScore += diceValue;
                            
                        }

                    }

                    if (rolledOne)
                    {
                        Console.WriteLine("\nDu kastade tyvärr en etta och förlorade rundans poäng");
                        roundActive = false;
                    }
                    else
                    {

                    Console.WriteLine($"\n Spelare: {players[i].GetPlayerName()}");
                    Console.WriteLine($"\n Poäng för rundan: {roundScore}");
                    Console.WriteLine("\nVill du kasta igen (k) stanna och spara poängen(s) eller avsluta(a)?");
                    string choice = Console.ReadLine() ?? "";
                    switch (choice)
                        {
                            case "a":
                            gameActive = false;
                            roundActive = false;
                            break;
                            case "k":
                            break;
                            case "s":
                            players[i].AddScore(roundScore);
                            roundActive = false;
                            break;
                            default:
                            Console.WriteLine("Ogiltigt val, skriv in 'a' för att avsluta eller 'k' för att kasta tärningarna igen eller 's' för att spara poängen för rundan");
                            break;

                            
                        }
            

                    
                    }

            
                }
                players[i].AddRound();
                players[i].PrintInformation();

                int score = players[i].GetScore();

                if (score >= 100)
                {
                    Console.WriteLine("\n Grattis! du har nått 100 eller över 100 poäng!");
                    gameActive = false;
                }
                }

        }



        
    }
    
}


/* 

Andra klasser om hade varit användbara hade kanske varit Game som hanterar hela spelet.

Scoreboard skulle kunna hantera poängställningen.

Turn skulle kunna hantera spelarens tur.


*/