using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_27
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var product = context.OrderDetails
                        .Select(x => new
                        {
                            ProductID = x.ProductId,
                            Amount = x.Quantity * x.UnitPrice * (1 - (decimal)x.Discount)
                        })
                        .GroupBy(g => g.ProductID)
                        .Select(x => new { ID = x.Key, TotalAmount = x.Sum(x => x.Amount) })
                        .Join(context.Products, a => a.ID, b => b.ProductId, (a, b) => new
                        {
                            ID = a.ID,
                            Name = b.ProductName,
                            TotalAmount = a.TotalAmount
                        })
                        .OrderByDescending(x=>x.TotalAmount)
                        .Take(1)
                        .ToList();

                    if (product.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ProductID",-15}{"ProductName",-30}{"TotalAmount",-15}");
                        Console.ResetColor();
                        Console.WriteLine();


                        foreach (var item in product)
                        {
                            Console.WriteLine($"{item.ID,-15}{item.Name,-30}{item.TotalAmount,-15}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Something went wrong !");
                        Console.ResetColor();
                        Console.WriteLine();
                    }

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 27");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
