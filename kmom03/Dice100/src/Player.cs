namespace Dice100.src;

public class Player
{
    private string _name;

    private int _score;

    private int _noOfRounds;

    public Player()
    {
        this._name = "";
        this._score = 0;
        this._noOfRounds = 0;
    }

    public void ResetPlayer()
    {
        this._score = 0;
        this._noOfRounds = 0;
    }

    
    public Player(string name)
    {
        this._name = name;
        this._score = 0;
        this._noOfRounds = 0;
        
    }

    public void SetPlayerName (string name)
    {
        this._name = name;
    }

    public void AddScore(int score)
    {
        this._score += score;
        
    }

    public void AddRound()
    {
        this._noOfRounds += 1;
    }

    public string GetInformation()
    {
        return ($"\n Spelares namn: {this._name} \n Spelarens poäng {this._score} \n Antal rundor för spelaren {this._noOfRounds}");
    }

    public int GetScore()
    {
        return this._score;
    }

    public string GetPlayerName()
    {
        return this._name;
    }

    public int GetNoOfRounds()
    {
        return this._noOfRounds;
    }
    




    
}