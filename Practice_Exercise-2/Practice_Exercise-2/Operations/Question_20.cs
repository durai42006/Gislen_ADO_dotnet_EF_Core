using Microsoft.EntityFrameworkCore;
using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_20
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var products = context.Orders
                        .Where(x => EF.Functions.DateDiffDay(x.OrderDate,x.ShippedDate)>30)
                        .Select(y => new { OrderID=y.OrderId, CustomerID=y.CustomerId, Days= EF.Functions.DateDiffDay(y.OrderDate, y.ShippedDate) })
                        .Join(context.Customers,x=>x.CustomerID, y=>y.CustomerId, (x,y) => new 
                        {
                            OrderID=x.OrderID,
                            CustomerName=y.ContactName,
                            Days=x.Days,
                        })
                        .ToList();


                    if(products.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"OrderID",-10}{"CustomerName",-30}{"Days",-10}");
                        Console.ResetColor();
                        Console.WriteLine();

                        foreach (var product in products)
                        {
                            Console.WriteLine($"{product.OrderID,-10}{product.CustomerName,-30}{product.Days,-10}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Something went wrong to show !");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 20");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
