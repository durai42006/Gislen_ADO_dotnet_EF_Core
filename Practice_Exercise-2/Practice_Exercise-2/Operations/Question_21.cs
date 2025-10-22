using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_21
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var shipper = context.Shippers
                        .Select(x => new { Name = x.CompanyName, Orders = x.Orders.Count() })
                        .OrderByDescending(x => x.Orders)
                        .FirstOrDefault();


                    if(shipper!=null)
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"ShipperName",-20}{"Orders",-10}");
                        Console.ResetColor();
                        Console.WriteLine();

                        Console.WriteLine($"{shipper.Name,-20}{shipper.Orders,-10}");
                        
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
                Console.WriteLine("Error at Question 21");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
