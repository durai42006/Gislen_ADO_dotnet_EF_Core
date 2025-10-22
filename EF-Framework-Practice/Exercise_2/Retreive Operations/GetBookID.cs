using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2.Retreive_Operations
{
    internal class GetBookID
    {
        public static List<int> BookIDs()
        {
            List<int> bookIDs = new List<int>();
            try
            {
                using (Library_Management_SystemEntities context = new Library_Management_SystemEntities())
                {
                    var IDs = context.Books
                        .Select(e=>e.BookID);
                    foreach (var id in IDs)
                    {
                        bookIDs.Add(id);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("Error at Getting Book ID !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
            

            return bookIDs;
        }
    }
}
