// Character p1 = new Warrior();
// Character p2 = new Mage();

// p1.Attack();
// p2.Attack();

// class Character
// {
//     public virtual void Attack()
//     {
//         Console.WriteLine("Character attack");
//     }
// }

// class Mage : Character
// {
//     public override void Attack()
//     {
//         Console.WriteLine("Mage attacks with magic");
//     }
// }

// class Warrior : Character
// {
//     public override void Attack()
//     {
//         Console.WriteLine("Warrior attacks with a sword");
//     }
// }
// class Program {
//     static void Main(string [] args){
//         Character p1=new Mage();
//         Character p2=new Warrior();
//         p1.Attack();
//         p2.Attack();
//     }
// }

// Dragon d = new Dragon();
// Mage m = new Mage();

// d.Fly();
// m.Heal();

interface Iflyable{void fly();}

interface Ihealable{void heal();}

class Dragon:Iflyable{
    public void fly(){Console.WriteLine("Dragon is flying");}

}

class Mage:Ihealable{
    public void heal(){Console.WriteLine("Mage is healing");}
}

class Program {
    static void Main(string [] args){
        Dragon d=new Dragon();
        Mage m= new Mage();
        d.fly();
        m.heal();
    }
}

// int[] marks=new int[4];

// marks[0]=60;
// marks[1]=70;
// marks[2]=80;
// marks[3]=90;
// Console.WriteLine($"First student marks : {marks[0]}");

// int [] marks=new int[4]{60,70,80,90};

// string [] days={"mon","tue","wed","thu"};

// foreach(string day in days){
//     Console.Write($"{day}\n");
// }


// int [] prices={450,120, 890,300};
// prices.Sort();
// Array.Reverse(prices);
// foreach (int price in prices){
// Console.Write($"{price}, ");
// }
// Console.Write(prices[0]);


// var cities=new List<string> {"jaipur","Delhi","Mumbai"};
// cities.Add("Surat");
// cities.Remove("Delhi");
// Console.WriteLine($"Total cities: {cities.Count}");

// foreach(string city in cities){
//     Console.WriteLine($"-{city}");
// }


// var studentScores = new Dictionary<string, int>
// {
//     { "Aarav", 88 },
//     { "Priya", 94 }
// };

// foreach (var item in studentScores)
// {
//     Console.WriteLine($"{item.Key}: {item.Value}");
// }
