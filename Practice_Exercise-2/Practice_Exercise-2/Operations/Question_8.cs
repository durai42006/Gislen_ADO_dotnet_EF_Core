using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_8
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var customers = context.OrderDetails
                        .Select(x => new { ID = x.OrderId, Amount = x.Quantity * x.UnitPrice * (1 - (decimal)x.Discount) })
                        .GroupBy(g => g.ID)
                        .Select(x => new { ID = x.Key, TotalAmount = x.Sum(z => z.Amount) })
                        .Join(context.Orders, x => x.ID, y => y.OrderId, (x, y) => new { x, y })
                        .GroupBy(g=>g.y.CustomerId)
                        .Select(z => new { CustomerID = z.Key, TotalAmount = z.Sum(d=>d.x.TotalAmount) })
                        .Where(x => x.TotalAmount>50000);



                    if (!customers.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No Customer exceeds 50000");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"CustomerID",-20}{"Amount",-20}");
                        Console.ResetColor();

                        foreach (var customer in customers)
                        {
                            Console.WriteLine($"{customer.CustomerID,-20}{customer.TotalAmount,-20}");
                        }
                        Console.WriteLine();
                    }

                        
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 8");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
