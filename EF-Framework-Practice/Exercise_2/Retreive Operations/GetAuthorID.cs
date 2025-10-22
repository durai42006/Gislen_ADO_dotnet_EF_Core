using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_2.Retreive_Operations
{
    internal class GetAuthorID
    {
        public static List<int> AuthorIDs()
        {
            List<int> authorIDs = new List<int>();
            try
            {
                using (Library_Management_SystemEntities context = new Library_Management_SystemEntities())
                {
                    authorIDs = context.Authors
                        .Select(e => e.AuthorID).ToList();
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error at Getting Book ID !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }


            return authorIDs;
        }
    }
}
