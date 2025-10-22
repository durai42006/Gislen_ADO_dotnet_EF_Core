using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirst.Models.Entities
{
    internal class Department
    {
        // Properties
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        // Navigation Properties
        public virtual ICollection<Student> Students { get; set; }
    }
}
