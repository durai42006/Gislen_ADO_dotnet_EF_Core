using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_12
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var bestProduct = context.SalesOrderDetails
                        .GroupBy(x => x.ProductId)
                        .Select(x => new { ProductID = x.Key, Quantity = x.Sum(x => x.OrderQty) })
                        .OrderByDescending(x => x.Quantity)
                        .Take(1)
                        .Join(context.Products, x => x.ProductID, y => y.ProductId, (x, y) => new { y.Name, x.Quantity })
                        .FirstOrDefault();


                    Console.WriteLine("BEST PRODUCT");
                    Console.WriteLine($"{bestProduct.Name,-15}{bestProduct.Quantity,-10}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 12");
                Console.WriteLine(ex);

            }
        }
    }
}
