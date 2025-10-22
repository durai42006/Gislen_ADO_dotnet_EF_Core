using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_10
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var orderAmount = context.SalesOrderHeaders
                        .GroupBy(g => g.OrderDate.Year)
                        .Select(x => new { OrderYear = x.Key, TotalSalesAmount = x.Sum(x=>x.TotalDue), TotalSales = x.Count() } ).ToList();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("-------------------------------------------------------------");
                    Console.ForegroundColor= ConsoleColor.Green;
                    Console.WriteLine($"{"Order Year",-15}{"Total Sales",-15}{"Total Amount",-15}");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("-------------------------------------------------------------");
                    Console.ResetColor();

                    foreach (var order in orderAmount)
                    {
                        Console.WriteLine($"{order.OrderYear,-15}{order.TotalSales,-15}{order.TotalSalesAmount,-15}");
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
