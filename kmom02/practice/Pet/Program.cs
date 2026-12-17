using PetProject;



// Skapa ett Husdjur‑objekt
Pet p = new Pet("Milo", "Cat");

// Lek en stund (10)
p.Play(10);
Console.WriteLine("Energy: " + p.GetEnergy());

// Fyll på med energi (20)
p.Eat(20);
Console.WriteLine("Energy: " + p.GetEnergy());

// Lek en lång stund (100)
p.Play(100);
Console.WriteLine("Energy: " + p.GetEnergy()); // Energin har tagit slut args