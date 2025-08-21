using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreStudentDept.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [MinLength(2)]
        [MaxLength(25)]
        public string ProjectName { get; set; } = null!;

        public virtual ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
    }
}
