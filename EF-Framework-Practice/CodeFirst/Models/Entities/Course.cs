using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirst.Models.Entities
{
    internal class Course
    {
        // Properties
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public decimal CourseFee { get; set; }

        // Navigation property
        public virtual ICollection<Student> Students { get; set; }
    }
}
