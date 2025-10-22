using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_9
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var categories = context.Products
                        .GroupBy(g=>g.CategoryId)
                        .Select(x => new { ID=x.Key, AvgAmount= x.Average(y=>y.UnitPrice)})
                        .Join(context.Categories, x=>x.ID, y=>y.CategoryId, (x,y) => new {x,y })
                        .Select(z => new {ID=z.x.ID, Name=z.y.CategoryName, AvgAmount=z.x.AvgAmount })
                        .ToList();

                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"CategoryID",-20}{"Name",-20}{"AverageAmount",-20}");
                    Console.ResetColor();

                    foreach(var category in categories)
                    {
                        Console.WriteLine($"{category.ID,-20}{category.Name,-20}{category.AvgAmount,-20}");
                    }
                    Console.WriteLine();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 9");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
