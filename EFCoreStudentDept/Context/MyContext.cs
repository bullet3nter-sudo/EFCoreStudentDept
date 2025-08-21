using EFCoreStudentDept.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCoreStudentDept.Context
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EFCoreStudentDeptDB;Trusted_Connection=True;");
        }


        public DbSet<Employee> Employees { get; set; } = null!;
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Project> Project { get; set; } = null!;
    }
}
