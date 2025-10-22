using Practice_Exercise_2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_Exercise_2.Operations
{
    internal class Question_16
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    //var employeeTerritories = context.Employees
                    //    .Select(x => new { ID = x.EmployeeId, Territories = x.Territories })
                    //    .ToList();

                    //foreach(var item in employeeTerritories)
                    //{
                    //    Console.WriteLine($"EMPID > {item.ID}");
                    //    foreach(var box in item.Territories)
                    //    {

                    //    }
                    //} --Pending


                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("PENDING");
                    Console.ResetColor();


                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Question 16");
                Console.ResetColor();
                Console.WriteLine(ex.ToString());

            }
        }
    }
}
