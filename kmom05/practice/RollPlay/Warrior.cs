using System.Reflection.PortableExecutable;

namespace RollPlay;

public class Warrior : Character
{
    private int _armor;
    public Warrior(string name, ISuperPower superPower) : base(name, superPower)
    {
      this._armor = 50;
        
    }

    public int GetArmor()
    {
        return this._armor;
    }

    public void ShieldBlock()
    {
        Console.WriteLine($"{GetName()} blocks!");
        
    }
    
    public override void Attack()
    {
        Console.WriteLine($"{GetName()} Hugger med svärd!");
    }


}