using System;


class Program
{
    static void Main(string[] args)
    {
        // Create students using default and parameterized constructors
        var s1 = new Student(); // default constructor, DateOfBirth stays null
        s1.FirstName = "Alice";
        s1.LastName = "Smith";

        var s2 = new Student("Bob", "Jones", new DateTime(2000, 5, 15));

        var s3 = new Student("Charlie", "Brown", null); // explicitly null DOB

        // Create additional students
        var s4 = new Student("Dana", "White", new DateTime(1998, 12, 1));

        // Display each student's information
        Console.WriteLine(s1);
        Console.WriteLine(s2);
        Console.WriteLine(s3);
        Console.WriteLine(s4);

        // Display total number of students using the static property
        Console.WriteLine($"\nTotal students created: {Student.TotalStudents}");
    }
}
