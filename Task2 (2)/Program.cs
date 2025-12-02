using System;

class Program
{
    //Defining the delegate
    public delegate double DiscountStrategy(double price);

    //Defining discount methods
    public static double FestivalDiscount(double price) => price * 0.8;  // 20% off
    public static double SeasonalDiscount(double price) => price * 0.9;  // 10% off
    public static double NoDiscount(double price) => price;              // No discount

    //Method that calculates final price using a delegate
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }

    static void Main()
    {
        double originalPrice = 1000;

        // Call CalculateFinalPrice using each discount method
        Console.WriteLine($"Festival Discount: {CalculateFinalPrice(originalPrice, FestivalDiscount)}");
        Console.WriteLine($"Seasonal Discount: {CalculateFinalPrice(originalPrice, SeasonalDiscount)}");
        Console.WriteLine($"No Discount: {CalculateFinalPrice(originalPrice, NoDiscount)}");

        //Call CalculateFinalPrice using a lambda expression (30% off)
        Console.WriteLine($"Lambda 30% Discount: {CalculateFinalPrice(originalPrice, price => price * 0.7)}");
    }
}
