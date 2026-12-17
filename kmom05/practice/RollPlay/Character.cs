namespace RollPlay;

public class Character
{
    private string _name;
    private int _level;
    private int _health;

    public Character(string name, ISuperPower superPower)
    {
        this._name = name;
        this._level = 1;
        this._health = 100;
        this._superPower = superPower;
    }

    public string GetName()
    {
        return this._name;
    }

    public void UseSuperPower()
    {
        this._superPower.Activate();
    }

    public int GetLevel()
    {
        return this._level;
    }

    public int GetHealth()
    {
        return this._health;
    }

    public virtual void Attack()
    {
        Console.WriteLine($"{this._name} attacks!");
    }

    public void TakeDamage(int damage)
    {
        this._health -= damage;

        if (this._health < 0)
        {
            this._health = 0;
        }
    }
}