using Exercise_3.MainModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3.DataAccess
{
    internal class GetCourseId
    {
        public static List<int> GetCourseIDs()
        {
            List<int> CourseIDs = new List<int>();
            try
            {
                using (MainContext context = new MainContext())
                {
                   CourseIDs = context.Courses.Select(s=>s.CourseID).ToList(); 
                }

                
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured at Getting course details");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }

            if (CourseIDs.Count <=0)
            {
                Console.WriteLine("No course is available");
            }

            return CourseIDs;
        }
    }
}
