using System;
using System.Collections.Generic;
using System.Linq;

// Book class
class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

// Student class
class Student
{
    public string Name { get; set; }
    public int RollNo { get; set; }
}

class Program
{
    static void Main()
    {
        //Task 1: Square numbers
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squaredNumbers = numbers.Select(n => n * n).ToList();
        Console.WriteLine("Squared Numbers:");
        foreach (var num in squaredNumbers) Console.WriteLine(num);

        //Task 2: Books priced above 1000
        List<Book> books = new List<Book>
        {
            new Book { Title = "C# in Depth", Price = 1500 },
            new Book { Title = "Learning Python", Price = 950 },
            new Book { Title = "Java Complete Reference", Price = 1200 },
            new Book { Title = "HTML & CSS", Price = 800 }
        };
        var premiumBooks = books.Where(b => b.Price > 1000).ToList();
        Console.WriteLine("\nPremium Books (Price > 1000):");
        foreach (var book in premiumBooks)
            Console.WriteLine($"{book.Title} - Rs. {book.Price}");

        //Task 3: Sort students alphabetically
        List<Student> students = new List<Student>
        {
            new Student { Name = "Isha", RollNo = 1 },
            new Student { Name = "Rabina", RollNo = 2 },
            new Student { Name = "Roshni", RollNo = 3 },
            new Student { Name = "Gita", RollNo = 4 }
        };
        var sortedStudents = students.OrderBy(s => s.Name).ToList();
        Console.WriteLine("\nStudents sorted alphabetically:");
        foreach (var student in sortedStudents)
            Console.WriteLine(student.Name);
    }
}
