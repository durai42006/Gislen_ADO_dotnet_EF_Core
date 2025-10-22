using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_7
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var customerRecentOrders = context.Orders
                        .GroupBy(g => g.CustomerId)
                        .Select(x => new { CustomerID = x.Key, OrderDate = x.Select(y => y.OrderDate.Value).OrderByDescending(d => d).FirstOrDefault() })
                        .ToList();

                    foreach(var item in customerRecentOrders)
                    {
                        Console.WriteLine($"{item.CustomerID,-15}{item.OrderDate,-15}");
                    }

                    
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 7");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
