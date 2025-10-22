using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.CRUD_Operations
{
    public class Display
    {
        public static void Show()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    //Display data from DB
                    foreach(var item in context.Departments)
                    {
                        Console.WriteLine($"{item.DeptID} | {item.DeptName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Display : {0}",ex.Message);
            }
        }
    }
}
