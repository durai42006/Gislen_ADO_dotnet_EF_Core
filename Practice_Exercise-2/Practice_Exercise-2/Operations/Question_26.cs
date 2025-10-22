using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_26
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    // This code throw error

                    int categoryId = 1; 


                    int totalProductsInCategory = context.Products
                        .Where(p => p.CategoryId == categoryId)
                        .Select(p => p.ProductId)
                        .Distinct()
                        .Count();


                    var result = context.Orders
                        .Join(context.OrderDetails,
                            o => o.OrderId,
                            od => od.OrderId,
                            (o, od) => new { o.CustomerId, od.ProductId })
                        .Join(context.Products,
                            temp => temp.ProductId,
                            p => p.ProductId,
                            (temp, p) => new { temp.CustomerId, p.CategoryId, p.ProductId })
                        .Where(x => x.CategoryId == categoryId)
                        .GroupBy(x => x.CustomerId)
                        .Where(g => g.Select(x => x.ProductId).Distinct().Count() == totalProductsInCategory)
                        .Join(context.Customers,
                            g => g.Key,
                            c => c.CustomerId,
                            (g, c) => new
                            {
                                CustomerName = c.ContactName,
                                CategoryName = context.Categories
                                    .Where(cat => cat.CategoryId == categoryId)
                                    .Select(cat => cat.CategoryName)
                                    .FirstOrDefault()
                            })
                        .ToList();



                    if (result.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"CustomerName",-30}{"Categoryname",-20}");
                        Console.ResetColor();
                        Console.WriteLine();


                        foreach (var item in result)
                        {
                            Console.WriteLine($"{item.CustomerName, -30} | {item.CategoryName, -20}");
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
                Console.WriteLine("Error at Question 26");
                Console.ResetColor();
                Console.WriteLine(ex.Message);

            }
        }
    }
}
