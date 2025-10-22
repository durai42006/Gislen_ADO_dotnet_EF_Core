using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_1
    {
        public static void Answer()
        {  
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Products.Select(p => new
                    {
                        p.Name,
                        p.ProductNumber,
                        p.ListPrice,
                    }).ToList();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("---------------------------------------------------------------------");
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{"Product Name",-35}{"Product Number",-35}{"List Price",-35}");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("---------------------------------------------------------------------");
                    Console.ResetColor();
                    Console.WriteLine();

                    foreach (var product in products)
                    {
                        Console.WriteLine($"{product.Name,-35}{product.ProductNumber,-35}{product.ListPrice,-35}");
                    }
                }
            }
            catch(Exception ex) 
            {
                Console.WriteLine("Error at Question 1");
                Console.WriteLine(ex);
            }
        }
    }
}
