using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EFCoreStudentDept.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }

        [MinLength(2)]
        [MaxLength(25)]
        public string DeptName { get; set; } = null!;

        public virtual ICollection<Employee> Employee { get; set; } = new HashSet<Employee>();
    }
}
