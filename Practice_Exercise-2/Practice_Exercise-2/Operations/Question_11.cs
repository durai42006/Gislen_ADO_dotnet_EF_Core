using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_11
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.OrderDetails
                        .GroupBy(g => g.ProductId)
                        .Select(x => new { ID = x.Key, TotalQuantity = x.Sum(y => y.Quantity) })
                        .OrderByDescending(x => x.TotalQuantity)
                        .Join(context.Products, x=>x.ID, y=>y.ProductId, (x,y) => new { x,y})
                        .Select(z => new { ID=z.x.ID, Name=z.y.ProductName, TotalQuantity=z.x.TotalQuantity})
                        .Take(3)
                        .ToList();

                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"ID",-10}{"Product Name",-30}{"TotalQuantity",-20}");
                    Console.ResetColor();

                    foreach(var product in products)
                    {
                        Console.WriteLine($"{product.ID,-10}{product.Name,-30}{product.TotalQuantity,-20}");
                    }
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 11");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
