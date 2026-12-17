
namespace MittProjekt;
public class Dog : Animal

{
    private bool _breed;

    public Dog(string name, bool breed) : base(name)
    {
        this._breed = breed;
    }

    public override void MakeSound()
    {
        Console.WriteLine("Woof!");
    }
}