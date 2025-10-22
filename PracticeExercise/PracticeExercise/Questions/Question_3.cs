using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_3
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Products.OrderByDescending(p=>p.ListPrice).Select(p=>p.Name).Take(10).ToList();

                    foreach (var product in products)
                    {
                        Console.WriteLine(product);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 3");
                Console.WriteLine(ex);
            }
        }
    }
}
