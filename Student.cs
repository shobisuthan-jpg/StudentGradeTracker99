
using System;

public class Student
{
    public string Name { get; private set; }
    public int RollNumber { get; private set; }
    public double Marks { get; private set; }

    public Student(string name, int rollNumber, double marks)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");

        if (rollNumber <= 0)
            throw new ArgumentException("Roll number must be positive.");

        if (!double.IsFinite(marks) || marks < 0 || marks > 100)
            throw new ArgumentException("Marks must be between 0 and 100.");

        Name = name;
        RollNumber = rollNumber;
        Marks = marks;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("\n--- Student Details ---");
        Console.WriteLine($"Name       : {Name}");
        Console.WriteLine($"Roll Number: {RollNumber}");
        Console.WriteLine($"Marks      : {Marks:F2}/100");
    }
}
