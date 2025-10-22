using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_25
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {

                    //var cutomers = context.Orders
                    //    .Join(context.OrderDetails, x=>x.OrderId, y=>y.OrderId, (x, y) => new { x,y})
                    //    .Join(context.Customers, a=>a.x.CustomerId, b=>b.CustomerId, (a,b) => new { a,b})
                    //    .GroupBy(g => new { g.b.CustomerId, g.a.x.OrderId})
                    //    .OrderBy(h=>h.Select(v=>v.a.y.Quantity * v.a.y.UnitPrice * (1 -(decimal)  v.a.y.Discount) ))
                    //    .Select(c => new
                    //    {
                    //        CustomerID = c.Key.CustomerId,
                    //        CustomerName = c.Select(x=>x.b.ContactName),
                    //        OrderID = c,
                    //        TotalSales = 
                    //    })


                    // all customers 
                    var customers = context.Orders
                        .Join(context.OrderDetails, x => x.OrderId, y => y.OrderId, (x, y) => new { x, y })
                        .Select(z => new { OrderID = z.x.OrderId, CustomerID = z.x.CustomerId, TotalAmount = z.y.Quantity * z.y.UnitPrice * (1 - (decimal)z.y.Discount) })
                        .Join(context.Customers, a => a.CustomerID, b => b.CustomerId, (a, b) => new { OrderID = a.OrderID, CustomerName = b.ContactName, TotalAmount = a.TotalAmount })
                        .GroupBy(g => g.CustomerName)
                        .Select(c => new
                        {
                            CustomerName = c.Key,
                            OrderID = c.OrderByDescending(x => x.TotalAmount).FirstOrDefault().OrderID,
                            TotalAmount = c.OrderByDescending(x => x.TotalAmount).FirstOrDefault().TotalAmount,
                        })
                        .ToList();


                    // Single answer
                    //var customers = context.Orders
                    //   .Join(context.OrderDetails, x => x.OrderId, y => y.OrderId, (x, y) => new { x, y })
                    //   .Select(z => new { OrderID = z.x.OrderId, CustomerID = z.x.CustomerId, TotalAmount = z.y.Quantity * z.y.UnitPrice * (1 - (decimal)z.y.Discount) })
                    //   .Join(context.Customers, a => a.CustomerID, b => b.CustomerId, (a, b) => new { OrderID = a.OrderID, CustomerName = b.ContactName, TotalAmount = a.TotalAmount })
                    //   .OrderByDescending(x => x.TotalAmount)
                    //   .Take(1);



                    if (customers.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"CustomerName",-30}{"OrderID",-15}{"Amount",-10}");
                        Console.ResetColor();
                        Console.WriteLine();


                        foreach (var item in customers)
                        {
                            Console.WriteLine($"{item.CustomerName,-30}{item.OrderID,-15}{item.TotalAmount,-10}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Something went wrong !");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 25");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
