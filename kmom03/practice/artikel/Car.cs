namespace artikel;

public class Car
{
    private const int NUMBER_OF_WHEELS = 4;
    private static int _numberOfCars = 0;

    private string _model;
    private Engine _engine;

    public Car(string model, Engine engine)
    {
        this._model = model;
        this._engine = engine;
        _numberOfCars++;
    }

    public static int GetNumberOfCars()
    {
        return _numberOfCars;
    }

    public static int GetNumberOfWheels()
    {
        return NUMBER_OF_WHEELS;
    }

    public string GetInformation()
    {
        return $"This car is a {this._model} and has {this._engine.GetHorsePower()} hp.";
    }
}