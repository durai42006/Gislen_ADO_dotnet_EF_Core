using Microsoft.EntityFrameworkCore;
using PracticeExercise.DTO;
using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_16
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    int empId=101;
                    string sp = $"EXEC uspGetEmployeeManagers {empId}";

                    var managers = context.Database.SqlQueryRaw<EmpManagersDTO>(sp);

                    foreach (var item in managers)
                    {
                        Console.WriteLine($"{item.FirstName,-20}{item.ManagerFirstName,-20}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 16");
                Console.WriteLine(ex);

            }
        }
    }
}
