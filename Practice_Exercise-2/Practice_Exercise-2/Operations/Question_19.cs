using Microsoft.EntityFrameworkCore;
using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_19
    {
        public static void Answer()
        {
            try
            {
                TimeSpan datadiff;

                using (MainContext context = new MainContext())
                {
                    var shippers = context.Orders
                        .GroupBy(g => g.ShipVia)
                        .Select(x => new { ID = x.Key, AvgDays = x.Average(y =>  EF.Functions.DateDiffDay(y.OrderDate, y.ShippedDate) ) })
                        .Join(context.Shippers, a=>a.ID, b => b.ShipperId, (a, b) => new
                        {
                            ShipperName = b.CompanyName,
                            AvgDeliveryDays = a.AvgDays,
                        })
                        .ToList();


                    if (shippers.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ShipperName",-20}{"AvgDays",-10}");
                        Console.ResetColor();
                        Console.WriteLine();

                        foreach (var shipper in shippers)
                        {
                            Console.WriteLine($"{shipper.ShipperName,-20}{shipper.AvgDeliveryDays,-10}");
                        }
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
                Console.WriteLine("Error at Question 19");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
