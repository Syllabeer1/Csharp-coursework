namespace practice1;

public class AnimalHandler : IAnimalHandler
{
    private List<Animal> _animals = new List<Animal>();

    public void AddAnimal(Animal animal)
    {
        this._animals.Add(animal);

    }

    public List<Animal> GetAnimals()
    {
        return this._animals;
    }

    public void MakeAllSounds()
    {
        foreach (Animal animal in this._animals)
        {
            animal.MakeSound();
        }

    }

    public void PerformAllTricks()
    {
        foreach (Animal animal in this._animals)
        {
            if (animal is ITrainable trainable)
            {
                trainable.PerformTrick();
            }
        }
    }
}