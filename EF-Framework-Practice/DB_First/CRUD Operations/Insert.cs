

using System;

namespace DB_First.CRUD_Operations
{
    internal class Insert
    {
        public static void CreateAndInsert()
        {
            try
            {
                // Main context 
                using (EF_Demo context = new EF_Demo())
                {
                   
                    //create new instance
                    var department = new Department()
                    {
                        DeptID = 10,
                        DeptName = "Social Media",
                    };

                    context.Departments.Add(department);

                    Console.WriteLine("New instance state before insert : {0}", context.Entry(department).State);

                    context.SaveChanges();

                    Console.WriteLine("New instance state after insert : {0}", context.Entry(department).State);
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine("Error at : {0}",ex.StackTrace);
                Console.WriteLine(ex.Message);
            }
        }
    }
}
