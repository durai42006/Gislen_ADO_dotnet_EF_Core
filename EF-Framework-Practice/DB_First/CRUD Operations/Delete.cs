using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.CRUD_Operations
{
    internal class Delete
    {
        public static void Remove()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    //Get object
                    var item = context.Departments.Find(10);
                    Console.WriteLine("New instance state before insert : {0}", context.Entry(item).State);

                    //Remove data
                    context.Departments.Remove(item);
                    Console.WriteLine("New instance state after insert : {0}", context.Entry(item).State);

                    //Save modifications
                    context.SaveChanges();
                    Console.WriteLine("Item removed");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error at Display : {0}", ex.Message);
            }
        }
    }
}
