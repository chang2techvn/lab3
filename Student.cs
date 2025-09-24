using System;

public class Student
{
    private static int _nextId = 1;

    // Static property to track total number of students
    public static int TotalStudents { get; private set; }

    public int StudentID { get; private set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public DateTime EnrollmentDate { get; set; } = DateTime.Now;

    // Default constructor
    public Student()
    {
        StudentID = _nextId++;
        FirstName = default;
        LastName = default;
        DateOfBirth = null;
        TotalStudents++;
    }

    // Parameterized constructor
    public Student(string firstName, string lastName, DateTime? dateOfBirth)
    {
        StudentID = _nextId++;
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        TotalStudents++;
    }

    public override string ToString()
    {
        string dob = DateOfBirth.HasValue ? DateOfBirth.Value.ToString("yyyy-MM-dd") : "N/A";
        return $"ID: {StudentID}, Name: {FirstName} {LastName}, DOB: {dob}, Enrolled: {EnrollmentDate:yyyy-MM-dd HH:mm:ss}";
    }
}