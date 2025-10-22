using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_2
    {
        public static void Answer() {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employees = context.Employees.Where(e=>e.HireDate.Year>2010).Select(e=> e.BusinessEntity).ToList();

                    foreach (var employee in employees)
                    {
                        Console.WriteLine(employee.FirstName+" "+employee.MiddleName+ " " + employee.LastName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 2");
                Console.WriteLine(ex);
            }
        }
    }
}
