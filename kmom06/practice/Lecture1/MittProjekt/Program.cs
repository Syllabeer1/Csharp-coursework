using MittProjekt;

AnimalHandler handler = new AnimalHandler();

handler.AddAnimal(new Cat("Misse"));
handler.AddAnimal(new Dog("Fido", false));
handler.AddAnimal(new Cat("Simba"));

Console.WriteLine("Alla djur:");
handler.ShowAnimals();