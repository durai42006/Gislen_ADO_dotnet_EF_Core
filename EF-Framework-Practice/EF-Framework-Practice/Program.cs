using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace EF_Framework_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (EF_Test ef = new EF_Test())
            {
                List<Employee_Details> list = ef.Employee_Details.ToList();
                foreach(var item in list)
                {
                    Console.Write(item.Fullname+"\t");
                    Console.WriteLine(item.ID);
                }

                //loop when we don't know the columns

                foreach (var item in list)
                {
                    foreach (PropertyInfo prop in typeof(Employee_Details).GetProperties())
                    {
                        var value = prop.GetValue(item, null);
                    }
                    Console.WriteLine();
                }
                

            }
        }
    }
}
