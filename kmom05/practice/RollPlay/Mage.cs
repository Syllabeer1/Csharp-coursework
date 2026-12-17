namespace RollPlay;

public class Mage : Character
{
    private int _mana;
    public Mage(string name, ISuperPower superPower)
        : base(name, superPower)
    {
        this._mana = 200;
    }

    public int GetMana()
    {
        return this._mana;
    }

    public void CastSpell()
    {
        Console.WriteLine($"{GetName()} slänger iväg en spell!");
    }

     public override void Attack()
    {
        Console.WriteLine($"{GetName()} Anfaller med besvärjelser!");
    }
}