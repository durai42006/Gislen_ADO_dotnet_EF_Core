using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.Bulk_Operations
{
    internal class BulkInsert
    {
        public static void Insert()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    //1.Use AddRange()
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("Bulk insert using AddRange");
                    Console.ResetColor();

                    var newEmployees = new List<Employee_Details>
                    {
                        new Employee_Details { ID = 111, Fullname = "Sandhya Krishnan", Department = 2 },
                        new Employee_Details { ID = 112, Fullname = "Rohit Sharma", Department = 3 },
                        new Employee_Details { ID = 113, Fullname = "Neha Patel", Department = 1 },
                    };

                    context.Employee_Details.AddRange(newEmployees);
                    context.SaveChanges();

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("----------INSERTED Successfully----------");
                    Console.ResetColor();

                    //2.Use Thirdparty
                    Console.ForegroundColor = ConsoleColor.DarkMagenta;
                    Console.WriteLine("Bulk insert using Third party");
                    Console.ResetColor();

                    var freshEmployees = new List<Employee_Details>
                    {
                        new Employee_Details { ID = 114, Fullname = "Sabari khan", Department = 3 },
                        new Employee_Details { ID = 115, Fullname = "Sriram pandiyan", Department = 2 },
                        new Employee_Details { ID = 116, Fullname = "Pravin patel", Department = 1 },
                    };

                    context.Employee_Details.BulkInsert(freshEmployees);

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("----------INSERTED Successfully----------");
                    Console.ResetColor();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
