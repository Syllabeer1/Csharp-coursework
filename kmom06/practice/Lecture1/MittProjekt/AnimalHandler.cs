using System.Collections.Generic;

namespace MittProjekt;
public class AnimalHandler

{
    private List<Animal> _animals = new List<Animal>();

    public void AddAnimal(Animal animal)
    {
        this._animals.Add(animal);
    }

    public void ShowAnimals()
    {
        foreach (Animal animal in this._animals)
        {
            animal.MakeSound();        }
    }
}