// using System.Reflection.PortableExecutable;

// Character hero1 = new Character();
// hero1.Name = "Arjun";

// Character hero2 = new Character();
// hero2.Name = "Maya";

// Console.WriteLine($"{hero1.Name} - HP: {hero1.Health}");
// Console.WriteLine($"{hero2.Name} - HP: {hero2.Health}");


// ---
//Character hero1 = new Character("Arjun");
//Console.WriteLine($"{hero1.Name} joined! HP: {hero1.Health}");

// ---
//Character hero = new Character("Arjun");
//hero.TakeDamage(20);
//Console.WriteLine(hero.Health);

////hero.Health = 999; gives error since Health's setter is private and thus Health can only be changed inside the class definition.
//Console.WriteLine(hero.Health);

// ---
//Warrior w = new("Thor");
//Mage m = new("Merlin");
//w.HeavySlash();
//m.CastFireball();

//---
List<Character> squad = new()
{
	new Warrior("Thor"),
	new Mage("Merlin"),
	new Dragon("Smaug")
};

foreach (Character c in squad)
{
	c.Attack();
	if (c is IFlyable flyer) flyer.Fly();
	c.TakeDamage(25);
	Console.WriteLine($"HP left: {c.Health}\n");
}
