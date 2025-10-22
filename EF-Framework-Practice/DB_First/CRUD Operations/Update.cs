using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.CRUD_Operations
{
    internal class Update
    {
        public static void Modify()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    //Get object 
                    var obj = context.Employee_Details.Find(105);

                    Console.WriteLine("New instance state before insert : {0}", context.Entry(obj).State);

                    //Change value
                    Console.WriteLine("Enter name >");
                    obj.Fullname = Console.ReadLine();

                    Console.WriteLine("New instance state after insert : {0}", context.Entry(obj).State);

                    //save changes 
                    context.SaveChanges();
                    Console.WriteLine("New instance state after save : {0}", context.Entry(obj).State);

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at update : {0}", ex.Message);
            }
        }
    }
}
