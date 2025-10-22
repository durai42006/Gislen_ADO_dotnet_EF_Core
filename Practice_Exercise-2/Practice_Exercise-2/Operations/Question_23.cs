using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_23
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    //var products = context.Orders
                    //    .Join(context.OrderDetails, x => x.OrderId, y => y.OrderId, (x, y) => new { x, y })
                    //    .GroupBy(z => z.x.CustomerId)
                    //    .Select(a => new { CustomerID = a.Key, Products = a.Select(b => b.y.ProductId).ToList() });

                    var customerCount = context.Customers.Count();

                    var products = context.Orders
                        .Join(context.OrderDetails, x => x.OrderId, y => y.OrderId, (x, y) => new { custID = x.CustomerId, prodID = y.ProductId })
                        .Join(context.Products, x => x.prodID, y => y.ProductId, (x, y) => new { x, y })
                        .GroupBy(g => g.x.prodID)
                        .Where(a => a.Select(k => k.x.custID).Distinct().Count() == customerCount)
                        .Select(z => new { ProdID = z.Select(x => x.x.prodID), ProdName = z.Select(x => x.y.ProductName) })
                        .ToList();


                    if (products.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ProductID",-20}{"ProductName",-30}");
                        Console.ResetColor();
                        Console.WriteLine();


                        foreach (var item in products)
                        {
                            Console.WriteLine($"{item.ProdID,-10}{item.ProdName,-30}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No Products ordered by all customers!");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 23");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
