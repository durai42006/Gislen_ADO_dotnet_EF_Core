using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_22
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var employee = context.Orders
                        .Join(context.OrderDetails, a => a.OrderId, b => b.OrderId, (a, b) => new { a, b })
                        .GroupBy(g => new { Year = g.a.OrderDate.Value.Year, EmpID = g.a.EmployeeId })
                        .Select(x => new { Year = x.Key.Year, EmpID = x.Key.EmpID, Totalsales = x.Sum(z => z.b.Quantity * z.b.UnitPrice * (1 - (decimal)z.b.Discount)) })
                        .GroupBy(g => g.Year)
                        .Select(e => new { Year = e.Key, EmpID = e.OrderByDescending(l=>l.Totalsales).FirstOrDefault().EmpID, TotalSales = e.OrderByDescending(l => l.Totalsales).FirstOrDefault().Totalsales })
                        .Join(context.Employees, i=>i.EmpID, o=>o.EmployeeId, (i, o) => new { Year=i.Year, EmpName=o.FirstName+" "+o.LastName, TotalSales=i.TotalSales })
                        .ToList();
                    

                    if(employee.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"Year",-10}{"EmpName",-30}{"TotalSales",-10}");
                        Console.ResetColor();
                        Console.WriteLine();


                        foreach(var item in employee)
                        {
                            Console.WriteLine($"{item.Year,-10}{item.EmpName,-30}{item.TotalSales,-10}");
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
                Console.WriteLine("Error at Question 22");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
