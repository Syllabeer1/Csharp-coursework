namespace practice1;

public interface IAnimalHandler
{
    void AddAnimal(Animal animal);
    List<Animal> GetAnimals();
    void MakeAllSounds();
    void PerformAllTricks();
}