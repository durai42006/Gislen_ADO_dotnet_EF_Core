using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_13
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Products
                        .GroupBy(g=>g.CategoryId)
                        .Select(x => new { CatID=x.Key, AvgPrice = x.Average(x=>x.UnitPrice) })
                        .Join(context.Products, x=>x.CatID, y=>y.CategoryId, (x,y) => new {x,y })
                        .Select(z => new {ID=z.y.ProductId, Name=z.y.ProductName, UnitPrice= z.y.UnitPrice, CatAvg=z.x.AvgPrice})
                        .Where(x=>x.UnitPrice>x.CatAvg)
                        .ToList();

                    if(products.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor= ConsoleColor.Yellow;
                        Console.WriteLine($"{"ID",-10}{"ProductName",-35}{"UnitPrice",-15}{"CategoryAvgPrice",-20}");
                        Console.ResetColor();

                        foreach(var product in products)
                        {
                            Console.WriteLine($"{product.ID,-10}{product.Name,-35}{product.UnitPrice,-15}{product.CatAvg,-20}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor=ConsoleColor.Red;
                        Console.WriteLine("No Products is available to show");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 13");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
