using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp_University_EFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp_University_EFCore
{
    public class  UniversityDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(connectionString: "Server=DESKTOP-5EA9HJU ; Database=UniversityDbEFCore ; Trusted_Connection=True;TrustServerCertificate=True ;");
        }


        public DbSet<Student> Student { get; set; } 
        public DbSet<Department> Department { get; set; } 
        public DbSet<Instructor> Instructor { get; set; } 
        public DbSet<Topic> Topic { get; set; } 
        public DbSet<Course> Course { get; set; } 

    }
}
