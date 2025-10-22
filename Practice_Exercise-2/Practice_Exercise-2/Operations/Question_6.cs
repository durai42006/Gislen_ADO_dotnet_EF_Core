using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_6
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var customers = context.Orders
                        .Where(x => x.OrderDate.Value.Year == 1997)
                        .Where(g => !context.Orders.Where(x=>x.OrderDate.Value.Year==1998).Any(y=>y.CustomerId==g.CustomerId))
                        .Join(context.Customers, x=>x.CustomerId, y=>y.CustomerId, (x,y)=>new { ID=x.CustomerId,Name= y.ContactName})
                        .ToList();

                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine("----------------------------------------------");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{"CustomerID",-15}{"CustomerName",-15}");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("----------------------------------------------");
                    Console.ResetColor();

                    foreach (var customer in customers)
                    {
                        Console.WriteLine($"{customer.ID,-15}{customer.Name,-15}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 6");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
