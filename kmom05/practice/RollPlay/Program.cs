using RollPlay;

Warrior warrior = new Warrior("Pelle");
Mage mage = new Mage("Rikard");
Archer archer = new Archer("Fredrik");

warrior.Attack(); // ger utskriften Conan attacks!
mage.Attack(); // ger utskriften Merlin attacks!
archer.Attack(); // ger utskriften Robin attacks!

mage.TakeDamage(25);

Console.WriteLine(mage.GetHealth());  // ger utskriften 75

archer.ShootArrow();
warrior.ShieldBlock();
mage.CastSpell();

List<Character> party = new List<Character>();

party.Add(new Warrior("Rollo"));
party.Add(new Archer("FRollo"));
party.Add(new Mage("MRollo"));

foreach (Character character in party)
{
    character.Attack();
}
