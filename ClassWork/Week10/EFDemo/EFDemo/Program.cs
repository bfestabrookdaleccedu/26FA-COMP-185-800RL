namespace EFDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new COMP185StudentContext();

            Console.WriteLine($"Database path: {db.DbPath}");


            //C = Create -> Insert student
            Console.WriteLine("Inserting a new student");

            db.Add(new Student
                {
                    FirstName = "John",
                    LastName = "Smith"
                }
            );
            db.SaveChanges();


            //R = Read -> Select student
            Console.WriteLine("Querying for a student");
            var student = db.Students
                .Where(s => s.FirstName == "John")
                .OrderBy(s => s.StudentId)
                .LastOrDefault();

            Console.WriteLine($"Found: {student.FirstName} {student.LastName} version: {student.StudentId}");

            //U = Update -> Update student
            Console.WriteLine("Updating student's name and assign a grade");

            student.FirstName = "Jim";
            student.Grades.Add(new Grade
            {
                Score = 89.5,
                Letter = "B+"
            });
            db.SaveChanges();

            //D = Delete -> Remove the student
            Console.WriteLine("Remove student from class.");

            student = db.Students
                .Where(s => s.LastName == "Smith")
                .OrderBy(s => s.StudentId)
                .FirstOrDefault();
            Console.WriteLine($"Found: {student.FirstName} {student.LastName} version: {student.StudentId}");

            db.Remove(student);
            db.SaveChanges();
        }
    }
}
