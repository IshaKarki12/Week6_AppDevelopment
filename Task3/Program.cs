using System;

class Program
{
    // Method that processes numbers based on a condition
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int number in numbers)
        {
            if (condition(number))
            {
                Console.WriteLine(number);
            }
        }
    }

    static void Main()
    {
        int[] numbers = { 5, 8, 12, 3, 20, 7, 15 };

        Console.WriteLine("Only even numbers:");
        // Pass a Func delegate for even numbers
        ProcessNumbers(numbers, number => number % 2 == 0);

        Console.WriteLine("\nOnly numbers greater than 10:");
        // Pass a Func delegate for numbers greater than 10
        ProcessNumbers(numbers, number => number > 10);
    }
}
