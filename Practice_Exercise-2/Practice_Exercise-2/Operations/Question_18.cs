using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_18
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employees = context.Employees
                        .Select(x => new
                        {
                            EmpId = x.EmployeeId,
                            EmpName = x.FirstName + " " + x.LastName,
                            OrderDate = x.Orders.Select(x => x.OrderDate).FirstOrDefault()
                        })
                        .ToList();

                    if (employees.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"EmpID",-10}{"EmpName",-30}{"FirstOrder",-20}");
                        Console.ResetColor();
                        Console.WriteLine();

                        foreach(var item in employees)
                        {
                            Console.WriteLine($"{item.EmpId,-10}{item.EmpName,-30}{item.OrderDate,-20}");
                        }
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
                Console.WriteLine("Error at Question 18");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
