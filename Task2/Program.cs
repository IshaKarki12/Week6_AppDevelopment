using System;

// Step 1: Create a delegate
public delegate int Calculate(int a, int b);

class Program
{
    // Step 2: Write two methods
    public static int Add(int x, int y) => x + y;
    public static int Subtract(int x, int y) => x - y;

    static void Main()
    {
        // Step 3: Use the delegate to call both methods
        Calculate calcAdd = Add;
        Calculate calcSubtract = Subtract;

        Console.WriteLine($"Addition: {calcAdd(10, 5)}");      // Calls Add
        Console.WriteLine($"Subtraction: {calcSubtract(10, 5)}"); // Calls Subtract
    }
}
