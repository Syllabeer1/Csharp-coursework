using Dice100.src;

using System.Collections.Generic;

public class DiceHand
{
    private const int DEFAULT_NUMBER_OF_DICE = 5;

    private List<Die> _hand;



    public DiceHand()
    {
        this._hand = new List<Die>();

        for (int i = 0; i < DEFAULT_NUMBER_OF_DICE; i++)
        {
            this._hand.Add(new Die());
        }

        
    }

    public DiceHand(int sides)

    {
        this._hand = new List<Die>();
        
        for (int i = 0; i < DEFAULT_NUMBER_OF_DICE; i++)
        {
            this._hand.Add(new Die(sides));
        }
    }

    public void SetDiceSides(int sides)
    {
        for (int i = 0; i < this._hand.Count; i++)
        {
            this._hand[i] = new Die(sides);
        }
    }


    public void RollAll()

    {
        foreach (Die die in this._hand)
        {
            die.Roll();
        }
        

    }

    public int GetTotal()
    {

        int total = 0;

        foreach (Die die in this._hand)
        {

            if (die.GetValue() == 1)
            {
                return 0;
            }
            else
            {
                total = total + die.GetValue();
            }
         
          
        }
        return total;



        
    }

    public string GetHandAsString(bool ascii = false)
    {
        string result = "";
        foreach (Die die in this._hand)
        {
            if (ascii == true)
            {
                result += AsciiArt.PrintDie(die.GetValue());

            }
            else
            {
                result += die.GetValue() + " ";
            }

            
        }
        

        return result.TrimEnd();
    }


}