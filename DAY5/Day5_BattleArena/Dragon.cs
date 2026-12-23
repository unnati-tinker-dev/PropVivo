class Dragon : Character, IFlyable
{
	public Dragon(string name) : base(name) { }
	public override void Attack()
	{
		Console.WriteLine($"{Name} breaths fire!");
	}
	public void Fly()
	{
		Console.WriteLine($"{Name} takes flight!");
	}
}