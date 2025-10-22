using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_14
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    //var employees = context.OrderDetails
                    //    .GroupBy(g => g.OrderId)
                    //    .Select(x => new { ID = x.Key, TotalAmount = x.Sum(y => y.Quantity * y.UnitPrice * (1 - (decimal)y.Discount)) })
                    //    .Join(context.Orders, x => x.ID, y => y.OrderId, (x, y) => new { x, y })
                    //    .Select(z => new { OrderID = z.x.ID, OrderAmount = z.x.TotalAmount, EmpID = z.y.EmployeeId })
                    //    .GroupBy(g => g.EmpID)
                    //    .Join(context.Employees, x => x.Key, y => y.EmployeeId, (a, b) => new { a, b })
                    //    .Select(z => new { EmpID = z.a.Key, EmpName = z.b.FirstName + " " + z.b.LastName, TotalAmount = z.a.Sum(g => g.OrderAmount) })
                    //    .ToList();


                    var employees = context.Employees.Select(x => new
                    {
                        EmployeeID = x.EmployeeId,
                        EmployeeName = x.FirstName + " " + x.LastName,
                        TotalSales = x.Orders.Select(x => x.OrderDetails.Sum(x => x.UnitPrice * x.Quantity * (1-(decimal)x.Discount))).Sum()
                    });






                    if (employees.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"EmpID",-15}{"EmpName",-30}{"TotalAmount",-20}");
                        Console.ResetColor();

                        foreach (var item in employees)
                        {
                            Console.WriteLine($"{item.EmployeeID,-15}{item.EmployeeName,-30}{item.TotalSales,-20}");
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
                Console.WriteLine("Error at Question 14");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
