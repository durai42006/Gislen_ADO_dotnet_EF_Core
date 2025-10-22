using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirst.Models.Entities
{
    internal class Student
    {
        // Properties
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int DepartmentID { get; set; }

        // Navigation Property
        public virtual Department Department { get; set; }

        public virtual ICollection<Course> Courses { get; set; }

    }
}
