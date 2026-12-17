

namespace MittProjekt;
public abstract class Animal

{
    private string _name;

    protected Animal(string name)
    {
        this._name = name;
    }

    public abstract void MakeSound();
}