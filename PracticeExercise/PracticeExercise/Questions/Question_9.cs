using PracticeExercise.DTO;
using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_9
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employees = context.Employees.Select(e => new EmpDeptDTO
                    {
                        EmpID = e.BusinessEntityId,
                        EmpName = e.BusinessEntity.FirstName + e.BusinessEntity.LastName + e.BusinessEntity.LastName,
                        EmpDeptName = e.EmployeeDepartmentHistories.Select(e => e.Department.Name).ToList()
                    });



                    foreach (var employee in employees)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{employee.EmpID,-20}{employee.EmpName,-20}");
                        Console.ResetColor();
                        foreach(var dept in employee.EmpDeptName)
                        {
                            Console.WriteLine($"{dept}");
                        }
                        Console.ForegroundColor= ConsoleColor.Cyan;
                        Console.WriteLine("------------------------------------------");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question ");
                Console.WriteLine(ex);
            }
        }
    }
}
