using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.DataGet
{
    internal class CustomerIDs
    {
        public static List<int> GetCustomerIDs()
        {
            List<int> list = new List<int>();
            try
            {
                using(MainContext context = new MainContext())
                {
                    list = context.Customers.Select(c=>c.CustomerId).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error occured in Getting Customer ID");
                Console.WriteLine(ex);
            }

            return list;
        }

    }
}
