using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
namespace First_Project.Models
{
    public class Context : DbContext 
    {
        public Context() { }
        public Context(DbContextOptions options) { }
       public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Trainee> Trainees { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<creResult> creResults { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=HAZEM-LAP-TOP-O;Initial Catalog=Training center;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            modelBuilder.Entity<Instructor>().HasData(
                new Instructor
                {
                    Id = 1,
                    Name = "Hazem lotfy",
                    Image = "hazem.jpg",
                    Salary = 30000,
                    Address = "Cairo",
                    DepartmentID = 1,
                    CourseID = 1
                },


                new Instructor
                {
                    Id = 2,
                    Name = "Mohamed",
                    Image = "Mohamed.jpg",
                    Salary = 8000,
                    Address = "Cairo",
                    DepartmentID = 2,
                    CourseID = 2
                },


                new Instructor
                {
                    Id = 3,
                    Name = " Ali",
                    Image = "Ali.jpg",
                    Salary = 8000,
                    Address = "Cairo",
                    DepartmentID = 3,
                    CourseID = 3
                },

                new Instructor
                {
                    Id = 4,
                    Name = "Mohsen",
                    Image = "Mohsen.jpg",
                    Salary = 8000,
                    Address = "Cairo",
                    DepartmentID = 4,
                    CourseID = 4
                },
                new Instructor
                {
                    Id = 5,
                    Name = "mourad",
                    Image = "mourad.jpg",
                    Salary = 8000,
                    Address = "Cairo",
                    DepartmentID = 1,
                    CourseID = 5
                },
                new Instructor
                {
                    Id = 6,
                    Name = "Mazen",
                    Image = "Mazen.jpg",
                    Salary = 8000,
                    Address = "Cairo",
                    DepartmentID = 4,
                    CourseID = 6
                },
                new Instructor
                {
                    Id = 7,
                    Name = "Shehab",
                    Image = "Shehab.jpg",
                    Salary = 8000,
                    Address = "Cairo",
                    DepartmentID = 3,
                    CourseID = 7
                });

            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    Name = "C# Programming",
                    Degree = 100,
                    Mindegree = 60,
                    DepartmentID = 1,
                    Hours = 54
                },
                new Course
                {
                    Id = 2,
                    Name = "Database Systems",
                    Degree = 100,
                    Mindegree = 50,
                    DepartmentID = 2,
                    Hours = 54
                },
                new Course
                {
                    Id = 3,
                    Name = "MVC",
                    Degree = 100,
                    Mindegree = 60,
                    DepartmentID = 3,
                    Hours = 54
                },
                new Course
                {
                    Id = 4,
                    Name = "Client Side",
                    Degree = 100,
                    Mindegree = 50,
                    DepartmentID = 4,
                    Hours = 48
                },
                new Course
                {
                    Id = 5,
                    Name = "OOP",
                    Degree = 100,
                    Mindegree = 60,
                    DepartmentID = 1,
                    Hours = 42
                },
                new Course
                {
                    Id = 6,
                    Name = "Angular",
                    Degree = 100,
                    Mindegree = 50,
                    DepartmentID = 4,
                    Hours = 30
                },
                new Course
                {
                    Id = 7,
                    Name = "API",
                    Degree = 100,
                    Mindegree = 60,
                    DepartmentID = 3,
                    Hours = 18
                }
       );

            modelBuilder.Entity<Trainee>().HasData(
                new Trainee { Id = 1, Name = "Khaled Hazem", Image = "trainee1.jpg", Grade = 90, Address = "Cairo", DepartmentID = 1 },
                new Trainee { Id = 2, Name = "Sara Mohamed", Image = "trainee2.jpg", Grade = 85, Address = "Assiut", DepartmentID = 1 },
                new Trainee { Id = 3, Name = "Ahmed Yasser", Image = "trainee3.jpg", Grade = 70, Address = "Alexandria", DepartmentID = 2 },
                new Trainee { Id = 4, Name = "Mona Tarek", Image = "trainee4.jpg", Grade = 75, Address = "Cairo", DepartmentID = 2 },
                new Trainee { Id = 5, Name = "Omar Khaled", Image = "trainee5.jpg", Grade = 88, Address = "Assiut", DepartmentID = 3 },
                new Trainee { Id = 6, Name = "Nourhan Adel", Image = "trainee6.jpg", Grade = 92, Address = "Cairo", DepartmentID = 3 },
                new Trainee { Id = 7, Name = "Mahmoud Hassan", Image = "trainee7.jpg", Grade = 81, Address = "Mansoura", DepartmentID = 4 },
                new Trainee { Id = 8, Name = "Eman Ibrahim", Image = "trainee8.jpg", Grade = 77, Address = "Assiut", DepartmentID = 4 },
                new Trainee { Id = 9, Name = "Ali Fathy", Image = "trainee9.jpg", Grade = 68, Address = "Cairo", DepartmentID = 1 },
                new Trainee { Id = 10, Name = "Laila Hossam", Image = "trainee10.jpg", Grade = 95, Address = "Alexandria", DepartmentID = 2 }
);

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "Computer Science", Manager = "Dr. Ahmed " },
                new Department { Id = 2, Name = "Information Systems", Manager = "Dr. Mohamed" },
                new Department { Id = 3, Name = "Backend Tool", Manager = "Dr. Christeen" },
                new Department { Id = 4, Name = "Forntend Tool", Manager = "Dr. Sara " }
);

            modelBuilder.Entity<creResult>().HasData(
                new creResult { Id = 1, Degree = 95, TraineeID = 1, CourseID = 1 },
                new creResult { Id = 2, Degree = 88, TraineeID = 1, CourseID = 5 },
                new creResult { Id = 3, Degree = 70, TraineeID = 2, CourseID = 2 },
                new creResult { Id = 4, Degree = 82, TraineeID = 2, CourseID = 3 },
                new creResult { Id = 5, Degree = 76, TraineeID = 3, CourseID = 4 },
                new creResult { Id = 6, Degree = 60, TraineeID = 4, CourseID = 6 },
                new creResult { Id = 7, Degree = 85, TraineeID = 5, CourseID = 1 },
                new creResult { Id = 8, Degree = 93, TraineeID = 6, CourseID = 7 },
                new creResult { Id = 9, Degree = 78, TraineeID = 7, CourseID = 2 },
                new creResult { Id = 10, Degree = 89, TraineeID = 8, CourseID = 3 },
                new creResult { Id = 11, Degree = 91, TraineeID = 9, CourseID = 4 },
                new creResult { Id = 12, Degree = 30, TraineeID = 10, CourseID = 6 }
);

       


        }
    }
}
