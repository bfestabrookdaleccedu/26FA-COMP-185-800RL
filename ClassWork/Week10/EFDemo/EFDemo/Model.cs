using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFDemo
{
    internal class Model
    {
    }

    public class  COMP185StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Grade> Grades { get; set; }
        
        public string DbPath { get; }

        public COMP185StudentContext()
        {
            //Get operating system specific app folder
            var folder = Environment.SpecialFolder.ApplicationData;
            //Turn that folder path into a string
            var path = Environment.GetFolderPath(folder);
            
            DbPath = System.IO.Path.Join(path, "COMP185StudentContext.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlite($"Data Source={DbPath}");
    }

    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public List<Grade> Grades { get; } = new();
    }

    public class Grade
    {
        public int GradeId { get; set; }
        public double Score { get; set; }
        public string Letter {  get; set; }

        //Create foreign key
        public int StudentId { get; set; }
        public Student Student { get; set; }
    }
}


//dotnet ef database update