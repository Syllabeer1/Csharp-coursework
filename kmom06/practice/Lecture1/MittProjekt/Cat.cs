

namespace MittProjekt;
public class Cat : Animal
{
    private static int _catCounter = 0;

    public Cat(string name) : base(name)
    {
        Cat._catCounter++;
    }

    public static int GetCatCounter()
    {
        return Cat._catCounter;
    }

    public override void MakeSound()
    {
        Console.WriteLine("Mjau");
    }

}