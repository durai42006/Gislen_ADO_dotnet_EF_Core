using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_17
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employees = context.Orders
                        .GroupBy(g => g.EmployeeId)
                        .Select(x => new { ID = x.Key.Value, Count = x.Select(y => y.CustomerId).Distinct().Count() })
                        .Join(context.Employees,x=>x.ID, y=>y.EmployeeId, (x, y) => new 
                        {
                            ID=x.ID,
                            Name=y.FirstName+" "+y.LastName,
                            Count = x.Count,
                        })
                        .ToList();
                    //var employees = context.Orders
                    //   .GroupBy(g => g.EmployeeId)
                    //   .Select(x => new { ID = x.Key.Value, Count = x.Count() })
                    //   .ToList();

                    if (employees.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor= ConsoleColor.Yellow;
                        Console.WriteLine($"{"EmpID",-20}{"Name",-30}{"Count",-20}");
                        Console.ResetColor();
                        Console.WriteLine();

                        foreach (var employee in employees)
                        {
                            Console.WriteLine($"{employee.ID,-20}{employee.Name,-30}{employee.Count,-20}");
                        }
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Something went wrong to show !");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 17");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
