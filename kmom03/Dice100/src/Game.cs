using System;
using System.Collections.Generic;

namespace Dice100.src;

public class Game
{

    private List<Player> _players;

    private DiceHand _hand;

    private const int WINNING_SCORE = 100;

    public Game() : this(new List<Player> { new Player() })
    {
        
    }

    public Game(List<Player> players)
    {
        this._players = players;
        this._hand = new DiceHand();
    }

    private void ResetGame()
    {
        foreach (Player player in this._players)
        {
            player.ResetPlayer();
        }
    }
    private int InitializeGame()
    {
        ResetGame();

        string playerName = Menu.GetInput("\n Vad heter du?");
        this._players[0].SetPlayerName(playerName);

        string input = Menu.GetInput("\n Hur många sidor har din tärning? (4-20, lämna tomt eller skriv text för att använda 6 sidor ");

        int noOfSides = 6;

        if (input != "")
        {
            if (!int.TryParse(input, out noOfSides))
            {
                noOfSides = 6;
                
            }
        }
        
        this._hand.SetDiceSides(noOfSides);

        Menu.PrintMessage($"\n Du är välkommen till Dice100, {playerName}!");

        Menu.PrintMessage($"Du spelar med tärningar som har {noOfSides} sidor.");

        return noOfSides;
    }


    private void PlayGame(int noOfSides)

    {
         bool gameActive = true;

         while (gameActive)
            {
                for (int i = 0; i < this._players.Count; i++)
                { 

                    int roundScore = 0;
                    bool roundActive = true;
                    bool roundCompleted = false;

                    while (roundActive)
                    {
                    
                        this._hand.RollAll();

                        int roundTotal = this._hand.GetTotal();

                        Menu.PrintMessage(this._hand.GetHandAsString(true));

                        if (roundTotal == 0)
                    {
                        roundScore = 0;
                        Menu.PrintMessage("\n Du kastade tyvärr en etta och förlorade rundans poäng");
                        roundActive = false;
                        roundCompleted = true;
                    }
                    else
                    {
                        roundScore += roundTotal;
                        Menu.PrintMessage($"\n Spelare: {this._players[i].GetPlayerName()}");
                        Menu.PrintMessage($"\n Poäng för rundan: {roundScore}");
                        Menu.PrintMessage("\nVill du kasta igen (k) stanna och spara poängen(s) eller avsluta(a)?");

                        string choice = Menu.GetInput(""); 

                        switch (choice)
                            {
                                case "a":
                                gameActive = false;
                                roundActive = false;
                                break;
                                case "k":
                                break;
                                case "s":
                                this._players[i].AddScore(roundScore);
                                roundActive = false;
                                roundCompleted = true;
                                break;
                                default:
                                Menu.PrintMessage("Ogiltigt val, skriv in 'a' för att avsluta eller 'k' för att kasta tärningarna igen eller 's' för att spara poängen för rundan");
                                break;

                    }

                      
                  


        
                               
                        
                

                        
                        }

                
                    }
                    if (roundCompleted)
                    {
                        this._players[i].AddRound();
                        Menu.PrintMessage(this._players[i].GetInformation());
                    }

                    int score = this._players[i].GetScore();

                    if (score >= WINNING_SCORE)
                    {
                        Menu.PrintMessage("\n Grattis! du har nått 100 eller över 100 poäng!");
                        FileHandler.SaveToFile(this._players[i], noOfSides);
                        gameActive = false;
                    }
                    }

            }

        


    }


    private void StartGame()
        {

        int noOfSides = InitializeGame();
        PlayGame(noOfSides);
            

            
        }

public void Run()
    {
        // Setup
        string choice = "";

        while (choice != "4")
        {
            Menu.PrintMenu();
            choice = Menu.GetInput("\n Ditt val: ");

            switch (choice)
            {
                case "1":
                StartGame();
                break;
                case "2":
                Menu.PrintRules();
                    break;
                case "3":
                Menu.PrintTopList();
                break;
                case "4":
                    Menu.PrintMessage("\nDu har valt att avsluta! Hej då!");
                    break;
                default:
                    Menu.PrintMessage("Ogiltigt menyval");
                    break;
            }
        }
    }
}











