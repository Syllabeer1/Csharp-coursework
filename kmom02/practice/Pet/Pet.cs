namespace PetProject;

public class Pet

{
    private string _name;

    private string _species;

    public int _energy = 0;


public Pet(string name, string species)

    {
        this._name = name;
        this._species = species;
        this._energy = 50;

    }

public string GetName()
    {
        return this._name;
    }

public string GetSpecies()
    {
        return this._species;
    }

public int GetEnergy()
    {
        return this._energy;
    }

public void Eat(int amount)
    {
        this._energy += amount;


    }

public void Play(int time)
    {
        this._energy -= time;

        if (this._energy < 0)
        {
            this._energy = 0;
        }
    }



}