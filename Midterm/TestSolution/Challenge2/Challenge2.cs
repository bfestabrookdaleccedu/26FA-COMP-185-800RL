public class StudentTest
{
  public static void Main(string[] args)
  {
    // Create Student objects with different constructors
    Student student1 = new Student("John Doe", 3.75);
    Student student2 = new Student("Jane Smith", 4.0, 'A');

    // Display student information
    Console.WriteLine("Student Information:");
    Console.WriteLine($"{student1.Name} has a GPA of {student1.GPA} and a grade of {student1.Grade}");
    Console.WriteLine($"{student2.Name} has a GPA of {student2.GPA} and a grade of {student2.Grade}");

    // Test case for invalid GPA
    try
    {
      Student invalidStudent = new Student("Invalid", -1.0); // This will throw an exception
    }
    catch (ArgumentOutOfRangeException ex)
    {
      Console.WriteLine("Error: GPA cannot be negative. Exception message: {0}", ex.Message);
    }
  }
}

public class Student
{
  public string Name { get; set; }
  public char Grade { get; private set; } // Make Grade read-only after initialization
  public double GPA { get; private set; }

  public Student(string name, double gpa, char grade = '\0') // Optional grade argument
  {
    Name = name;
    GPA = gpa;

    if (grade != '\0') // Check if grade argument is provided
    {
      Grade = grade;
    }
    else
    {
      Grade = CalculateLetterGrade(gpa);
    }
  }

  private char CalculateLetterGrade(double gpa)
  {
    if (gpa >= 3.8)
    {
      return 'A';
    }
    else if (gpa >= 3.5)
    {
      return 'B';
    }
    else if (gpa >= 3.0)
    {
      return 'C';
    }
    else if (gpa >= 2.0)
    {
      return 'D';
    }
    else
    {
      return 'F';
    }
  }
}
