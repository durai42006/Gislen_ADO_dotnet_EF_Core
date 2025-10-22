using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.DTO
{
    internal class EmpDeptDTO
    {
        public int EmpID {  get; set; }
        public string EmpName { get; set; }

        public List<string> EmpDeptName { get; set; }
    }
}
