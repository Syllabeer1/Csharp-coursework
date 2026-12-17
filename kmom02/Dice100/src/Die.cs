using System;

namespace Dice100.src;

public class Die
{
    private const int MAX_NUMBER_OF_SIDES = 20;

    private const int MIN_NUMBER_OF_SIDES = 4;
    
    private static Random _dieRandom = new Random();

    private int _value;

    private int _sides;


    public Die()
    {
        this._sides = 6;
        this._value = _dieRandom.Next(1, this._sides + 1);

        

        
    }

    public Die(int sides)
    {
        this._sides = sides;
    
        if (this._sides > MAX_NUMBER_OF_SIDES)
        {
            this._sides = MAX_NUMBER_OF_SIDES;
        }

        else if (this._sides < MIN_NUMBER_OF_SIDES)
        {
            this._sides = MIN_NUMBER_OF_SIDES;
            
        }
        this._value = _dieRandom.Next(1, this._sides + 1);

        
    }

    public int GetValue()
    {
        return this._value;
    }

    public int GetSides()
    {
        return this._sides;
    }

    public string GetValueAsString()
    {
        
        return Convert.ToString(this._value);
        
    }

    public void Roll()
    {

        this._value = _dieRandom.Next(1, this._sides + 1);
       

        
    }



    

    
}

