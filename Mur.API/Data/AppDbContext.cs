using Microsoft.EntityFrameworkCore;
using Mur.API.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Mur.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<UserCourse> UserCourses { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>().HasData(
                new Course { Id = 1, Title = "C# старт", Descr = "Основы C#", LessonUrl = "/lessons/csharp" },
                new Course { Id = 2, Title = "JS для Web", Descr = "JavaScript с нуля", LessonUrl = "/lessons/js" },
                new Course { Id = 3, Title = "ASP.NET Core", Descr = "Создание веб-приложений", LessonUrl = "/lessons/aspnet" }
            );
        }
    }
}