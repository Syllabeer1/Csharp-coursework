namespace artikel;

public class Engine
{
    private int _horsePower;

    public Engine(int horsePower)
    {
        this._horsePower = horsePower;
        if (horsePower < 1)
        {
            this._horsePower = 1;
        }
    }

    public int GetHorsePower()
    {
        return this._horsePower;
    }
}