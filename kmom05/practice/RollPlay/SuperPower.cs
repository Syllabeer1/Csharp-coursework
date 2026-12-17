public class SuperPower : ISuperPower
{
    private string _name;
    private int _powerLevel;

    public SuperPower(string name, int powerLevel)
    {
        this._name = name;
        this._powerLevel = powerLevel;
    }

    public string GetName()
    {
        return this._name;
    }

    public int GetPowerLevel()
    {
        return this._powerLevel;
    }

    public void Activate()
    {
        Console.WriteLine(
            $"{this._name} activated with power {this._powerLevel}!");
    }
}