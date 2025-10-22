using DB_First.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.Other_Operations
{
    internal class Projections
    {
        public static void Projection_1()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    // retrieve employee id who are all born after 1990
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("---EMPLOYEE ID WHO BORN AFTER 1990---");
                    Console.ResetColor();
                    var box1 = context.Employee_Personal_Details
                                .Where(x=>x.DOB>new DateTime(1990,1,1))
                                .Select(x => x.EmpID)
                                .ToList();
                    foreach(var item in box1)
                    {
                        Console.WriteLine(item);
                    }

                    // retrieve employee name who are all born after 1990
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("---EMPLOYEE NAME WHO BORN AFTER 1990---");
                    Console.ResetColor();
                    var box2 = context.Employee_Personal_Details
                                .Where(x => x.DOB > new DateTime(1990, 1, 1))
                                .Select(x => x.Employee_Details.Fullname)
                                .ToList();
                    foreach (var item in box2)
                    {
                        Console.WriteLine(item);
                    }

                    // DTO class projection
                    Console.ForegroundColor = ConsoleColor.Magenta;
                    Console.WriteLine("---EMPLOYEE NAME & AGE (with DTO class)---");
                    Console.ResetColor();
                    var box3 = context.Employee_Personal_Details
                                .Select(e => new EmpNameAgeDTO 
                                    { 
                                        Name = e.Employee_Details.Fullname,
                                        Age = DateTime.Now.Year - e.DOB.Value.Year
                                    });
                    foreach (var item in box3)
                    {
                        Console.Write(item.Name+"\t");
                        Console.WriteLine(item.Age);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
