using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_24
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {

                    var suppliers = context.Suppliers
                        .Where(x=>x.Products.Count()>5)
                        .Select(x => new
                        {
                            ID=x.SupplierId,
                            Name = x.ContactName,
                            Count=x.Products.Count()
                        })
                        .ToList();



                    if (suppliers.Any())
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{"SupplierID",-20}{"SupplierName",-30}{"ProductCount",-10}");
                        Console.ResetColor();
                        Console.WriteLine();


                        foreach (var item in suppliers)
                        {
                            Console.WriteLine($"{item.ID,-20}{item.Name,-30}{item.Count,10}");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No Suppliers met condition to show");
                        Console.ResetColor();
                        Console.WriteLine();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 24");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
