using Microsoft.EntityFrameworkCore;
using PracticeExercise.DTO;
using PracticeExercise.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeExercise.Questions
{
    internal class Question_17
    {
        public static void Answer()
        {
            try
            {
                    using (MainContext context = new MainContext())
                    {
                        string sqlRawQuery = "SELECT Name as ProductName,ListPrice from Production.Product where ListPrice > 1000";

                    var products = context.Database.SqlQueryRaw<ProductListPriceDTO>(sqlRawQuery);

                    foreach (var product in products)
                        {
                            Console.Write(product.ProductName);
                            Console.Write("\t");
                            Console.WriteLine(product.ListPrice);
                        }
                    }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Question 17");
                Console.WriteLine(ex);

            }
        }
    }
}
