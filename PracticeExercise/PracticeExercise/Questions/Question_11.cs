using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_11
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var avgListPrice = context.Products
                        .GroupBy(g=>g.ProductSubcategoryId)
                        .Select(x=> new { SubCategoryID =  x.Key, AvgListPrice =  x.Average(x=>x.ListPrice) })
                        .Join(context.ProductSubcategories, 
                                x=>x.SubCategoryID,
                                y=>y.ProductSubcategoryId,
                                (x,y)=> new { SubCategoryName =y.Name , AverageAmount = x.AvgListPrice })
                        .ToList();

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{"CategoryName",-25}{"AverageAmount",-25}");
                    Console.ResetColor();
                    Console.WriteLine();
                    foreach(var item in avgListPrice)
                    {
                        Console.WriteLine($"{item.SubCategoryName,-25}{item.AverageAmount,-25}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 11");
                Console.WriteLine(ex);

            }
        }
    }
}
