using DB_First.Bulk_Operations;
using DB_First.CRUD_Operations;
using DB_First.Other_Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Insert.CreateAndInsert();

            //Display.Show();

            //Update.Modify();

            //Delete.Remove();

            //SP_Operations.Sp1();

            //Projections.Projection_1();

            //BulkInsert.Insert();
            Console.WriteLine("---------------------------------");
            Console.ForegroundColor= ConsoleColor.Yellow;
            Console.WriteLine("PROJECTS");
            Console.ResetColor();
            Console.WriteLine("---------------------------------");
            Sample.Check_1();
            Console.WriteLine();


            Console.WriteLine("---------------------------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("ASSIGNMENT ID WITH PROJECTS");
            Console.ResetColor();
            Console.WriteLine("---------------------------------");
            Sample.Check_2();
            Console.WriteLine();

            Console.WriteLine("---------------------------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("PROJECTS WITH EMPLOYEE NAME");
            Console.ResetColor();
            Console.WriteLine("---------------------------------");
            Sample.Check_3();

            Console.WriteLine("---------------------------------");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("PROJECTS WITH RATING");
            Console.ResetColor();
            Console.WriteLine("---------------------------------");
            Sample.Check_4();

        }
    }
}
