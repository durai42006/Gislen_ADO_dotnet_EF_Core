using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Management_System.LINQ_Operations
{
    internal class Projections
    {
        public static void Projection()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    // Without object
                    
                    var CourseList = context.StudentCourses
                        .Select(s => s.Cours.CourseName)
                        .Distinct()
                        .ToList();

                    foreach (var course in CourseList)
                    {
                        Console.WriteLine(course);
                    }

                    Console.WriteLine("-----------------------------------");

                    //with object
                    var CourseListName = context.StudentCourses
                       .Select(s => new { 
                        Courses = s.Cours.CourseName
                       })
                       .Distinct()
                       .ToList();

                    foreach (var course in CourseListName)
                    {
                        Console.WriteLine(course.Courses);
                    }

                    Console.WriteLine("-----------------------------------");

                    // Retrieve all students with count of courses they entrolled
                    var studentCourseCount = context.Students
                        .Select(s => new
                        {
                            s.Name,
                            Count = s.StudentCourses.Count
                        });

                    foreach(var item in studentCourseCount)
                    {
                        Console.WriteLine(item.Name+"\t"+item.Count);
                    }

                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error occured !");
                Console.ResetColor();
                Console.WriteLine(ex.Message);
            }
        }
    }
}
