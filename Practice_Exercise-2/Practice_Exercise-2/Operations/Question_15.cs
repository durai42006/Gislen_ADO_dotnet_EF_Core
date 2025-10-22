using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_15
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employees = context.Employees.Select(x => new
                    {
                        EmpID = x.EmployeeId,
                        EmpName = x.FirstName + " " + x.LastName,
                        OrderHandled = x.Orders.Where(y => y.OrderDate.Value.Year == 1997).Count()
                    })
                    .OrderByDescending(x=>x.OrderHandled)
                    .FirstOrDefault();

                    if(employees!=null)
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"EmpID",-10}{"EmpName",-20}{"Orders",-10}");
                        Console.ResetColor();

                        Console.WriteLine($"{employees.EmpID,-10}{employees.EmpName,-20}{employees.OrderHandled,-10}");

                        Console.WriteLine();
                        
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
                Console.WriteLine("Error at Question 15");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
