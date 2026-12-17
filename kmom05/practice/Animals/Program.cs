using practice1;

Dog dog = new Dog("Buster", false);

dog.Eat();   // från Animal

// Ger utskriften: Animal eats
dog.ShowInfo();  // från Dog

// Ger utskriften: Name: Buster
// The dog is not yet trained.
dog.MakeSound();  // från Dog

// Ger utskriften: Woof!

List<Animal> animals = new List<Animal>();

animals.Add(new Cat("MisseMjau"));
animals.Add(new Dog("Poppe", false));

foreach (Animal animal in animals)
{
    animal.MakeSound();
}

foreach (Animal animal in animals)
{
    animal.ShowInfo();

    if (animal is ITrainable trainable)
    {
        trainable.PerformTrick();
    }
}

IAnimalHandler handler = new AnimalHandler();

handler.AddAnimal(new Dog("Rex", false));
handler.AddAnimal(new Cat("Misse"));

Console.WriteLine("Sounds:");
handler.MakeAllSounds();

Console.WriteLine("\nTricks:");
handler.PerformAllTricks();
