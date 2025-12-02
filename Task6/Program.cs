using System;
using System.Collections.Generic;
using System.Linq;

// Booking class
class Booking
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public double Price { get; set; }
    public int DurationInDay { get; set; }
    public bool IsInternational { get; set; }
}

// Projected summary class
class BookingSummary
{
    public string CustomerName { get; set; }
    public string Destination { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
}

class Program
{
    static void Main()
    {
        // Sample list of bookings
        List<Booking> bookings = new List<Booking>
        {
            new Booking { CustomerName = "Isha", Destination = "Paris", Price = 25000, DurationInDay = 7, IsInternational = true },
            new Booking { CustomerName = "Rabina", Destination = "Pokhara", Price = 12000, DurationInDay = 5, IsInternational = false },
            new Booking { CustomerName = "Roshni", Destination = "Kathmandu", Price = 8000, DurationInDay = 3, IsInternational = false },
            new Booking { CustomerName = "Gita", Destination = "Tokyo", Price = 30000, DurationInDay = 6, IsInternational = true },
            new Booking { CustomerName = "Sita", Destination = "Chitwan", Price = 15000, DurationInDay = 4, IsInternational = false }
        };

        // Step 1: Filtering tours above Rs. 10,000 and duration more than 4 days
        var filtered = bookings
            .Where(b => b.Price > 10000 && b.DurationInDay > 4);

        // Step 2: Projecting into new list with CustomerName, Destination, Category, Price
        var projected = filtered
            .Select(b => new BookingSummary
            {
                CustomerName = b.CustomerName,
                Destination = b.Destination,
                Category = b.IsInternational ? "International" : "Domestic",
                Price = b.Price
            });

        // Step 3: Sorting by Category (Domestic first), then by Price
        var sorted = projected
            .OrderBy(b => b.Category)      // Domestic first
            .ThenBy(b => b.Price);

        // Step 4: Displaying each element
        Console.WriteLine("Summary of Tours:");
        foreach (var booking in sorted)
        {
            Console.WriteLine($"Customer: {booking.CustomerName}, Destination: {booking.Destination}, Category: {booking.Category}, Price: Rs. {booking.Price}");
        }
    }
}
