// program.cs
// Character hero1 = new Character();
// hero1.Name = "Arjun";

// Character hero2 = new Character();
// hero1.Name = "Maya";

// Console.WriteLine($"{hero1.Name} - HP: {hero1.Health}");
// Console.WriteLine($"{hero2.Name} - HP: {hero2.Health}");

// Character hero3 = new Character("Arjuna");
// Console.WriteLine($"{hero1.Name} joined! HP: {hero1.Health}");

// Character hero4 = new Character("Arjun");
// hero4.Takedamage(20);
// Console.WriteLine(hero1.Health);


// Character hero5 = new Character("Arjun");
// hero5.Takedamage(20);
// Console.WriteLine(hero1.Health);




// character.cs
// class Character
// {
// 	public string Name;
// 	public  int Health { get; private set; } = 100;
// 	public Character(string name= "")
// 	{
// 		Name = name;
// 	}

	


// 	public void Takedamage(int damage)
// 	{
// 		if (damage <= 0) return;
// 		Health -= damage;
// 	}


// class Character
// {
// 	public string Name;
// 	public  int Health { get; private set; } = 100;
// 	public Character(string name= "")
// 	{
// 		Name = name;
// 	}

	


// 	public void Takedamage(int damage)
// 	{
// 		if (damage <= 0) return;
// 		Health -= damage;
// 	}
	

// }




// Mage.cs
// class Mage : Character {
// 	public Mage(string name) : base(name) { }
// 	public void CastFireball()=>
// 		Console.WriteLine($"{Name} casts Fireball!");
// 		}



// Warrior.cs
// class Warrior : Character{
// 	public Warrior(string name) : base(name) { }
// 	public void HeavySlash()=>
// 				Console.WriteLine($"{Name} uses Heavy Slash!");
		
// }