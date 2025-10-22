using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_15
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    
                    var teritory = context.SalesOrderHeaders
                                    .GroupBy(g => g.TerritoryId)
                                    .Select(g => new
                                    {
                                        TerritoryId = g.Key,
                                        CustomerCount = g.Select(o => o.CustomerId).Distinct().Count(),
                                        TotalSalesAmount = g.Sum(o => o.TotalDue)
                                    })
                                    .Join(context.SalesTerritories,
                                          g => g.TerritoryId,
                                          t => t.TerritoryId,
                                          (g, t) => new
                                          {
                                              ID = g.TerritoryId,
                                              Name = t.Name,
                                              CustomerCount = g.CustomerCount,
                                              TotalSalesAmount = g.TotalSalesAmount
                                          })
                                    .ToList();


                    Console.WriteLine($"{"ID",-15}{"Name",-20}{"CustomerCount",-15}{"SalesAmount",-20}");
                    foreach(var item in teritory)
                    {
                        Console.WriteLine($"{item.ID,-15}{item.Name,-20}{item.CustomerCount,-15}{item.TotalSalesAmount,-20}");
                    }
                       
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 15");
                Console.WriteLine(ex);

            }
        }
    }
}
