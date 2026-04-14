using Day_02.Models;
using Microsoft.EntityFrameworkCore;

namespace Day_02.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ITIDbContext>();

            if (await context.Departments.AnyAsync())
            {
                return;
            }

            var departments = new List<Department>
            {
                new()
                {
                    Dept_Name = "Software Engineering",
                    Dept_Desc = "Focuses on backend, frontend, and architecture fundamentals.",
                    Dept_Location = "Nasr City",
                    Manager_hiredate = DateTime.UtcNow.AddYears(-4)
                },
                new()
                {
                    Dept_Name = "Data Science",
                    Dept_Desc = "Covers data analysis, ML basics, and model deployment.",
                    Dept_Location = "Smart Village",
                    Manager_hiredate = DateTime.UtcNow.AddYears(-3)
                },
                new()
                {
                    Dept_Name = "Network & Security",
                    Dept_Desc = "Covers networking, protocols, and security operations.",
                    Dept_Location = "Alex Branch",
                    Manager_hiredate = DateTime.UtcNow.AddYears(-2)
                }
            };

            await context.Departments.AddRangeAsync(departments);
            await context.SaveChangesAsync();

            var instructors = new List<Instructor>
            {
                new() { Ins_Name = "Ahmed Nabil", Ins_Degree = "MSc", Salary = 22000, Dept_Id = departments[0].Id },
                new() { Ins_Name = "Mona Adel", Ins_Degree = "PhD", Salary = 26000, Dept_Id = departments[1].Id },
                new() { Ins_Name = "Omar Tarek", Ins_Degree = "MSc", Salary = 21000, Dept_Id = departments[2].Id }
            };

            await context.Instructors.AddRangeAsync(instructors);
            await context.SaveChangesAsync();

            departments[0].ManagerId = instructors[0].Id;
            departments[1].ManagerId = instructors[1].Id;
            departments[2].ManagerId = instructors[2].Id;
            await context.SaveChangesAsync();

            var courses = new List<Course>
            {
                new() { Crs_Name = "ASP.NET Core API", Crs_Duration = 45, DepartmentId = departments[0].Id },
                new() { Crs_Name = "Angular Fundamentals", Crs_Duration = 40, DepartmentId = departments[0].Id },
                new() { Crs_Name = "Data Analysis with Python", Crs_Duration = 50, DepartmentId = departments[1].Id },
                new() { Crs_Name = "Machine Learning Basics", Crs_Duration = 55, DepartmentId = departments[1].Id },
                new() { Crs_Name = "Network Security", Crs_Duration = 42, DepartmentId = departments[2].Id }
            };

            await context.Courses.AddRangeAsync(courses);
            await context.SaveChangesAsync();

            var students = new List<Student>
            {
                new() { St_Fname = "Youssef", St_Lname = "Ali", St_Address = "Cairo", St_Age = 22, DepartmentId = departments[0].Id },
                new() { St_Fname = "Sara", St_Lname = "Hassan", St_Address = "Giza", St_Age = 21, DepartmentId = departments[0].Id },
                new() { St_Fname = "Mostafa", St_Lname = "Kamel", St_Address = "Cairo", St_Age = 23, DepartmentId = departments[1].Id },
                new() { St_Fname = "Nour", St_Lname = "Samir", St_Address = "Alex", St_Age = 22, DepartmentId = departments[1].Id },
                new() { St_Fname = "Karim", St_Lname = "Fouad", St_Address = "Mansoura", St_Age = 24, DepartmentId = departments[2].Id }
            };

            await context.Students.AddRangeAsync(students);
            await context.SaveChangesAsync();

            students[1].St_super = students[0].Id;
            students[3].St_super = students[2].Id;
            students[4].St_super = students[0].Id;
            await context.SaveChangesAsync();

            var insCourses = new List<InsCourse>
            {
                new() { Ins_Id = instructors[0].Id, Crs_Id = courses[0].Id, Evaluation = "Excellent" },
                new() { Ins_Id = instructors[0].Id, Crs_Id = courses[1].Id, Evaluation = "Very Good" },
                new() { Ins_Id = instructors[1].Id, Crs_Id = courses[2].Id, Evaluation = "Excellent" },
                new() { Ins_Id = instructors[1].Id, Crs_Id = courses[3].Id, Evaluation = "Very Good" },
                new() { Ins_Id = instructors[2].Id, Crs_Id = courses[4].Id, Evaluation = "Excellent" }
            };

            var studCourses = new List<StudCourse>
            {
                new() { St_Id = students[0].Id, Crs_Id = courses[0].Id, Grade = 92 },
                new() { St_Id = students[1].Id, Crs_Id = courses[1].Id, Grade = 88 },
                new() { St_Id = students[2].Id, Crs_Id = courses[2].Id, Grade = 90 },
                new() { St_Id = students[3].Id, Crs_Id = courses[3].Id, Grade = 85 },
                new() { St_Id = students[4].Id, Crs_Id = courses[4].Id, Grade = 91 }
            };

            await context.InsCourses.AddRangeAsync(insCourses);
            await context.StudCourses.AddRangeAsync(studCourses);
            await context.SaveChangesAsync();
        }
    }
}