
namespace practice1;
public class Animal
{
    private string _name;

    public Animal(string name)
    {
    this._name = name;
    }

  public string GetName()
  {
    return this._name;
  }

    protected void SetName(string newName)
  {
    this._name = newName;
  }

    public void Eat()
    {
        Console.WriteLine("Animal eats");
    }

  public virtual void ShowInfo()
  {
    Console.WriteLine($"Name: {this._name}");
  }

    public virtual void MakeSound()
    {
        Console.WriteLine("Some animal sound");
    }
}