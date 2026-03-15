using System;
using Microsoft.EntityFrameworkCore;

namespace StudentDatabaseAppV2
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }

    public class StudentContext : DbContext
    {
        public DbSet<Student> Students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=StudentDatabase.db");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            using (var db = new StudentContext())
            {
                db.Database.EnsureCreated();

                var newStudent = new Student
                {
                    Name = "Jagjit Kaur",
                    Email = "jagjit.kaur@student.com"
                };

                db.Students.Add(newStudent);
                db.SaveChanges();

                Console.WriteLine("Database initialized and student record created successfully.");
                Console.WriteLine("Press any key to exit.");
                Console.ReadKey();
            }
        }
    }
}


