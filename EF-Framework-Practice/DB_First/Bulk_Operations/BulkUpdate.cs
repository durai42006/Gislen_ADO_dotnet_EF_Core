using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.Bulk_Operations
{
    internal class BulkUpdate
    {
        public static void Update()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    // Later to practice - Becoz same as insert
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
