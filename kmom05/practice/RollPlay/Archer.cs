namespace RollPlay;

public class Archer : Character
{
    private int _arrows;
    public Archer(string name, ISuperPower superPower) : base(name, superPower)
    {
        this._arrows = 50;
    }

    public int GetArrows()

    {
        return this._arrows;
    }

    public void ShootArrow()
    {
        Console.WriteLine($"{GetName()} shoots an arrow!");
    }

     public override void Attack()
    {
        Console.WriteLine($"{GetName()} Skjuter iväg en pil!");
    }


}