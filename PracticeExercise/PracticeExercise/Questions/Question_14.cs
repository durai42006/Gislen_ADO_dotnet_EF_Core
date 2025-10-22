using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_14
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var customers = context.Customers
                            .Where(c => !context.SalesOrderHeaders.Any(o => o.CustomerId == c.CustomerId))
                            .Select(c => c.CustomerId)
                            .ToList();

                    var cust = from c in context.Customers
                               join so in context.SalesOrderHeaders
                               on c.CustomerId equals so.CustomerId
                               into groupData
                               from obj in groupData.DefaultIfEmpty()
                               where obj == null
                               select c.CustomerId;

                    if (cust.Count()<=0)
                    {
                        Console.WriteLine("No data");
                    }
                    foreach (var customer in cust)
                    {
                        Console.WriteLine(customer);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 14");
                Console.WriteLine(ex);
            }
        }
    }
}
