// // #:property PublishAot=false
// using System;

// class Program
// {
//     static void Main()
//     {
//         try
//         {
//             Console.Write("Enter a number to divide 100 by: ");
//             string? input = Console.ReadLine();
//             // int divisor = int.Parse(input); // Can throw FormatException or OverflowException
//             int divisor = int.Parse(input ?? "");
            
//             int result = 100 / divisor;     // Can throw DivideByZeroException
//             Console.WriteLine($"Result: {result}");

//             throw new Exception("Something is broken :(");
           
//         }
//         catch (FormatException ex)
//         {
//             Console.WriteLine($"Invalid input format: {ex.Message}");
//         }
//         catch (DivideByZeroException)
//         {
//             Console.WriteLine("Cannot divide by zero.");
//         }
//         catch (Exception ex) // Catch-all fallback (must come last)
//         {
//             Console.WriteLine("------------------------------------------");
//             Console.WriteLine($"Message: {ex.Message}");
//             // Console.WriteLine($"StackTrace: {ex.StackTrace}");
//             // Console.WriteLine($"InnerException: { ex.InnerException }");
//             Console.WriteLine("------------------------------------------");

//         }
//         finally
//         {
//             // Always executes, whether an exception occurred or not
//             Console.WriteLine("Execution attempt finished. Cleaning up resources...");
//         }
//     }
// }




using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Enter a number to divide 100 by: ");

            string? input = Console.ReadLine();
            int divisor = int.Parse(input ?? "");

            int result = 100 / divisor;
            Console.WriteLine($"Result: {result}");

            throw new Exception("Something is broken :(");
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Invalid input format: {ex.Message}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero.");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Number is too large or too small: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Message: {ex.Message}");
            Console.WriteLine("------------------------------------------");
        }
        finally
        {
            Console.WriteLine("Execution attempt finished. Cleaning up resources...");
        }
    }
}
