using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.CRUD_Operations
{
    public class SP_Operations
    {
        public static void Sp1()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    // Call the SP
                    var empDetails = context.displayEmployeeDetails();
                    
                    // access value returned from SP
                    Console.WriteLine(empDetails.First().Fullname);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
