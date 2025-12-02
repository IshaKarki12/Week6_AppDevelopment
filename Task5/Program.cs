using System;
using System.Collections.Generic;
using System.Linq;

// Cashier sales class
class CashierSales
{
    public string Name { get; set; }
    public double DailySales { get; set; }
}

class Program
{
    static void Main()
    {
        //Part 1: Aggregation
        List<CashierSales> salesList = new List<CashierSales>
        {
            new CashierSales { Name = "Rohit", DailySales = 15000 },
            new CashierSales { Name = "Anita", DailySales = 12000 },
            new CashierSales { Name = "Sujan", DailySales = 18000 },
            new CashierSales { Name = "Maya", DailySales = 10000 }
        };

        int totalCashiers = salesList.Count();
        double totalSales = salesList.Sum(s => s.DailySales);
        double maxSales = salesList.Max(s => s.DailySales);
        double minSales = salesList.Min(s => s.DailySales);
        double avgSales = salesList.Average(s => s.DailySales);

        Console.WriteLine("Supermarket Sales Summary:");
        Console.WriteLine($"Total Cashiers: {totalCashiers}");
        Console.WriteLine($"Total Sales: Rs. {totalSales}");
        Console.WriteLine($"Highest Sale: Rs. {maxSales}");
        Console.WriteLine($"Lowest Sale: Rs. {minSales}");
        Console.WriteLine($"Average Sale: Rs. {avgSales}");

        //Part 2: Quantifier Operators
        var applicants = new List<(string Name, int Age)>
        {
            ("Isha", 22),
            ("Rabina", 17),
            ("Roshni", 16),
            ("Gita", 18)
        };

        bool anyUnder18 = applicants.Any(a => a.Age < 18);
        bool allAbove16 = applicants.All(a => a.Age > 16);

        Console.WriteLine("\nElection Commission Check:");
        Console.WriteLine($"Are there any applicants under 18? {anyUnder18}");
        Console.WriteLine($"Are all applicants above 16? {allAbove16}");

                //Part 3: Element Operators
        var songs = new List<(string Title, int DurationInSeconds)>
        {
            ("Song A", 200),
            ("Song B", 300),
            ("Song C", 500),
            ("Song D", 650),
            ("Song E", 800)
        };

        var firstSong = songs.First();
        var lastSong = songs.Last();
        var firstAbove4Min = songs.First(s => s.DurationInSeconds > 240);  // 4 minutes = 240 sec
        var firstAbove10Min = songs.FirstOrDefault(s => s.DurationInSeconds > 600); // 10 min = 600 sec

        Console.WriteLine("\nMusic App Song Info:");
        Console.WriteLine($"First Song: {firstSong.Title}, Duration: {firstSong.DurationInSeconds} sec");
        Console.WriteLine($"Last Song: {lastSong.Title}, Duration: {lastSong.DurationInSeconds} sec");
        Console.WriteLine($"First Song > 4 min: {firstAbove4Min.Title}, Duration: {firstAbove4Min.DurationInSeconds} sec");
        Console.WriteLine($"First Song > 10 min: {(firstAbove10Min.Title ?? "None")}");
    }
}

