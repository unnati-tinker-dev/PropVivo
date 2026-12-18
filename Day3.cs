// // Console.WriteLine("Hello, World!");
// int attendance = 78;

// // if (attendance >= 75)
// // {
// // Console.WriteLine(Eligible for exam");
// // }
// // else 
// // {
// // Console.WriteLine("Attendance shortage");
// // }

// // ternary shorthand

// string status = (attendance >=75) ? "Pass" : "Detailed";

// Console.WriteLine("You are  " +status);


// for(int i=1;i<=3;i++)
// {
//     Console.WriteLine($"Attempt{i}");
// } 


// var battery=10;
// while(battery>0)
// {
//     Console.WriteLine($"Your battery percentage is {battery}");
//     battery --;

// }


// string[] squads = {"Quantum Compilers", "Star Stack", "Vibranium Core", "Binary Marvels" };
// foreach (var squad in squads)
// {
//   Console.WriteLine(squad);  
// }

// //String INterpolation
// var name ="<Unnati-Tinker>";
// Console.WriteLine($"Hello {name}");


// Console.Write("Enter your name: ");
// string? name = Console.ReadLine();

// Console.Write("Enter your Birth Year: ");
// int.TryParse(Console.ReadLine(), out int birthYear);

// //String Interpolation  ($"")

// Console.WriteLine($"Hi { name}, you are roughly {2026-birthYear} years old.");


var attempt = 3;
start;

Console.WriteLine("Enter your name");
string? name = Console.ReadLine();
if(string.IsNullOrEmptyEmpty {name})
{
    Attempt--;
if (Attempt==0)
    {
        goto AttemptCompleted;
    
    }
    else
    {
        
Console.WriteLine($"You have {attempt} attempt remain. ");
    }
    goto start;
}
year;

Console.WriteLine("Enter your birth year (yyyy):");
int.TryParse(Console.ReadLine(), out int birthYear);

Console.WriteLine($"Hey you are roughly {DateTime.Now.Year - birthYear} years old");

attemptCompleted;

Console.WriteLine("Your all attempts are over. Please try after some time. Thank You!");