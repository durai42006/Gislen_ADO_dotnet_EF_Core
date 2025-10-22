using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_4
    {
        public static void Answer()
        {
            try
            {

                using (MainContext context = new MainContext())
                {
                    Console.WriteLine();

                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine($"{"Firstname",-15}{"Middlename",-15}{"Lastname",-15}");
                    
                    Console.ForegroundColor= ConsoleColor.Yellow;
                    Console.WriteLine("------------------------------------------------------------");
                    Console.ResetColor();

                    var customers = context.Customers
                    .Join(
                        context.People, c => c.PersonId, p => p.BusinessEntityId, (cust, peop) => new { cust, peop }
                        )
                    .Join(
                        context.BusinessEntityAddresses,
                        people => people.peop.BusinessEntityId,
                        entityAddress => entityAddress.BusinessEntityId,
                        (people, entityAddress) => new { people, entityAddress }
                        )
                    .Join(
                        context.Addresses,
                        first => first.entityAddress.AddressId,
                        second => second.AddressId,
                        (first, second) => new
                        {
                            first.people.peop.FirstName,
                            first.people.peop.MiddleName,
                            first.people.peop.LastName,
                            second.City,
                        }
                        )
                    .Where(o => o.City == "London")
                    .Select(c => new { c.FirstName , c.MiddleName, c.LastName})
                    .OrderBy(p=> p.LastName);

                    foreach (var item in customers)
                    {
                        Console.WriteLine($"{item.FirstName,-15}{item.MiddleName,-15}{item.LastName,-15}");
                    }

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("------------------------------------------------------------");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 4");
                Console.WriteLine(ex);
            }
        }
    }
}
