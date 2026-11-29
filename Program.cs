
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Student Management App ===");

        Console.Write("Enter student name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Enter roll number: ");
        int rollNumber;

        if (!int.TryParse(Console.ReadLine(), out rollNumber))
        {
            Console.WriteLine("Invalid roll number.");
            return;
        }

        Console.Write("Enter marks: ");
        double marks;

        if (!double.TryParse(Console.ReadLine(), out marks))
        {
            Console.WriteLine("Invalid marks.");
            return;
        }

        try
        {
            Student student = new Student(name, rollNumber, marks);
            student.DisplayDetails();
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

