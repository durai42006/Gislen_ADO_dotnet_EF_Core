using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_13
    {
        public static void Answer()
        {
            try
            {
                using (MainContext context = new MainContext())
                {
                    var salesPeople = context.SalesOrderHeaders
                        .Where(x=>x.OrderDate.Year==2013)
                        .GroupBy(x=>x.SalesPersonId)
                        .Select(x=> new { SalesmanID = x.Key, Orders = x.Count() })
                        .OrderByDescending(x=>x.Orders)
                        .Take(5)
                        .Join(context.People, x=>x.SalesmanID, y=>y.BusinessEntityId, (x,y)=> new { Name=y.FirstName+" "+y.MiddleName+ " "+ y.LastName, OrdersCount = x.Orders })
                        .ToList();

                    foreach(var salesPerson in salesPeople)
                    {
                        Console.WriteLine($"{salesPerson.Name,-20}{salesPerson.OrdersCount,-10}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 13");
                Console.WriteLine(ex);

            }
        }
    }
}
