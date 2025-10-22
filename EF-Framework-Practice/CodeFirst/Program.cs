using CodeFirst.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeFirst.Models.Entities;

namespace CodeFirst
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                using (Context context = new Context())
                {
                    /* 1.Create db by force:true */

                    // context.Database.Initialize(true);



                    /* 2.Create Db by adding sample values*/

                    // Create and add departments
                    var departments = new List<Department>
                    {
                        new Department{ DepartmentName="Admin" },
                        new Department{ DepartmentName="IT" },
                        new Department{ DepartmentName="Marketing" },
                        new Department{ DepartmentName="HR" },
                        new Department{ DepartmentName="Finance" },
                    };

                    context.Departments.AddRange(departments);

                    // Create and add students
                    var students = new List<Student>
                    {
                        new Student{ FirstName="Alice", LastName="Arumugam", DepartmentID=1},
                        new Student{ FirstName="Bob", LastName="Boobathi", DepartmentID=2 },
                        new Student{ FirstName="Charlie", LastName="Chaplin",DepartmentID=3},
                    };

                    context.Students.AddRange(students);

                    // save changes
                    context.SaveChanges();



                    Console.ForegroundColor= ConsoleColor.Green;
                    Console.WriteLine("DB created and value inserted successfully :)");
                    Console.ResetColor();
                }
            }
            catch (Exception e)
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("Error occured at Main");
                Console.ResetColor();
                Console.WriteLine(e.Message);
            }
        }
    }
}
