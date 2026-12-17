namespace practice1;

public class Dog : Animal, ITrainable
{
  private bool _isTrained;

  public Dog(string name, bool isTrained) : base(name)
    {
        this._isTrained = isTrained;
    }

  public override void ShowInfo()
    {
        string info = "The dog is trained.";

        base.ShowInfo();
        if ( ! this._isTrained)
        {
            info = "The dog is not yet trained.";
        }
        Console.WriteLine(info);
    }

    public void PerformTrick()
    {
        Console.WriteLine($"{base.GetName()} performs a trick!");
    }

    public override void MakeSound()
    {
        Console.WriteLine("Woof!");
    }
}

