// int attendance = 78;

// if (attendance >= 75)
// {
//     Console.WriteLine("Eliglible for exam");
// }
// else
// {
//     Console.WriteLine("not eligible");
// }

// // ternary shorthand
// string status = (attendance >= 75) ? "Pass" : "Detained";

// Console.WriteLine("You are " +status);

//FOR
// for (int i =1; i<=3 ; i++)
// {
//     Console.WriteLine($"Attempt {i}");
// }

// WHILE
// var battery =10;
// while (battery>0)
// {
//     Console.WriteLine($"your battery percemtage is {battery}");
//     battery --;
// }

//FOREACH
// string[]squads = {"vibranium core","binary marvels","quantum compilers","stark stack"};
// foreach (var squad in squads)
// {
//     Console.WriteLine(squad);
// }

//CONSOLE I/O
// Console.Write("Enter your name: ");
// string?name = Console.ReadLine();

// Console.Write("Enter your birth year: ");
// int.TryParse(Console.ReadLine(), out int birthYear);

// //string interpolation($"")
// Console.WriteLine($"Hi {name},you are roughly {2026 - birthYear } years old");

var attempt = 3;
start:

Console.WriteLine("Enter your name: ");
string?name = Console.ReadLine();

if(string.IsNullOrEmpty (name) )
{
    attempt--;

if (attempt==0)
    {
        goto attemptCompleted;
    }
    else
    {
        Console.WriteLine($"you have {attempt} attempts remaining ");
    }
    goto start;
}

Console.WriteLine("Enter your birth year (yyyy) : ");
int.TryParse(Console.ReadLine(), out int birthYear);

Console.WriteLine($"Hey you are roughly {DateTime.Now.Year - birthYear} years old");

attemptCompleted:

Console.WriteLine("Your all attempts are over.please try after some time. thank you!");
