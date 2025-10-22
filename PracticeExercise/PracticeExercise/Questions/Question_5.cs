using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_5
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    Console.WriteLine();

                    var products = context.Products.Where(p=>p.SafetyStockLevel==0).Select(p=>p.Name).ToList();
                    if(products.Count==0)
                    {
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("No products match the condition");
                        Console.ResetColor();
                    }

                    else
                    {
                        foreach (var product in products)
                        {
                            Console.WriteLine(product);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 5");
                Console.WriteLine(ex);
            }
        }
    }
}
