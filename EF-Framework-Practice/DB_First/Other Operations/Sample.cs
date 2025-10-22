using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_First.Other_Operations
{
    /// <summary>
    /// This class is used to check the db updation will affect the fetched data from context or not
    /// </summary>
    internal class Sample
    {
        public static void Check_1()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    var projects = context.Projects;
                    int index = 1;
                    foreach (var project in projects)
                    {  
                        Console.WriteLine("{0}. {1}",index,project.ProjectName);
                        index++;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static void Check_2()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    var projects = context.Employee_Project_Assignments;

                    foreach(var project in projects)
                    {
                        Console.Write(project.AssignmentID + "\t");
                        Console.WriteLine(project.Project.ProjectName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static void Check_3()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    var projects = context.Employee_Project_Assignments;

                    foreach (var project in projects)
                    {
                        Console.Write(project.AssignmentID+"\t");
                        Console.Write(project.Employee_Details.Fullname+"\t");
                        Console.WriteLine(project.Project.ProjectName);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static void Check_4()
        {
            try
            {
                using (EF_Demo context = new EF_Demo())
                {
                    var projects = context.Employee_Project_Assignments;

                    foreach (var project in projects)
                    {
                        Console.WriteLine(project.AssignmentID+"\t"+ project.Rating);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

    }
}
