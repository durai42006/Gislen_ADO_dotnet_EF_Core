using MigDemo.Models;
using System.Linq;

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            //using (var context = new MyDbContext())
            //{
            //    var students = context.Students.FirstOrDefault();

            //    students.FirstName = "NewName";

            //    context.Students.Update(students);

            //    context.SaveChanges();

            //    Console.WriteLine("Name changed !");

            //}
            Console.WriteLine("Creating tables in DB");
            Console.WriteLine();

        }
        catch (Exception ex)
        {
            Console.WriteLine("Error ");
            Console.WriteLine(ex);
        }
    }
}
