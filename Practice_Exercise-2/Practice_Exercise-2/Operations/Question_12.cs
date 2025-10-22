using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_12
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Products
                        .Join(context.Suppliers, x=>x.SupplierId, y=>y.SupplierId, (x,y) => new { x,y})
                        .Join(context.Categories, a=>a.x.CategoryId, b=>b.CategoryId, (a,b) => new { a, b })
                        .Select(z => new {ProductID=z.a.x.ProductId  ,ProductName=z.a.x.ProductName, CategoryName= z.b.CategoryName, SupplierName= z.a.y.ContactName })
                        .ToList();

                    if(products.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ProductID",-15}{"ProductName",-30}{"CategoryName",-30}{"SupplierName",-30}");
                        Console.ResetColor();

                        foreach (var product in products)
                        {
                            Console.WriteLine($"{product.ProductID,-15}{product.ProductName,-30}{product.CategoryName,-30}{product.SupplierName,-30}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("No Data to display");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 12");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
