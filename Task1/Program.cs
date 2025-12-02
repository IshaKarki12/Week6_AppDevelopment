using System;

namespace Week6_Task1
{
    class Program
    {
        static void Main(string[] args)
        {
            var rect = new Rectangle { Length = 5, Breadth = 3 };
            Console.WriteLine(rect.ShowDetails());
            Console.WriteLine($"Area: {rect.GetArea()}");
            Console.WriteLine($"Perimeter: {rect.GetPerimeter()}");
        }
    }
}
