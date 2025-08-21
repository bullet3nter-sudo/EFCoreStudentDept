using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreStudentDept.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }

        [MinLength(3)]
        [MaxLength(20)]
        [Column("EmpName")]
        public string EmpName { get; set; } = null!;

        [ForeignKey("Department")]
        public int DeptId { get; set; }

        [ForeignKey("Project")]
        public int ProjectId { get; set; }

        public virtual Department Department { get; set; } = null!;
        public DbSet<Project> Project { get; set; } = null!;
    }
}

