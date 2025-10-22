using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_10
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    

                    var products = context.Products
                        .GroupJoin(context.OrderDetails, x=>x.ProductId, y=>y.ProductId, (x,prod) => new { x,prod})
                        .SelectMany(z=>z.prod.DefaultIfEmpty(),
                        (x,y)=> new { ID=x.x.ProductId, Name=x.x.ProductName, Orders=y})
                        .Where(t=>t.Orders==null)
                        .Select(a => new { a.ID, a.Name})
                        .ToList();

                    if(products.Any())
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ID",-10}{"Name",-20}");
                        Console.ResetColor();

                        foreach (var item in products)
                        {
                            Console.WriteLine($"{item.ID,-10}{item.Name,-20}");
                        }
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("All Products ordered atleast one time");
                        Console.ResetColor();
                    }

                       
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 10");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
