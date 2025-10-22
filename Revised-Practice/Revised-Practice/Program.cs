using Revised_Practice.Classes;

namespace Revised_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OldClass obj = new OldClass();


            
            obj.Add(10, 20);

            Console.WriteLine();

            obj.Sub(50, 10);

            // Above Add(), Sub() methods are defined that OldClass.


            Console.WriteLine();

            // Below Mul() method is not defined in OldClass. 
            // But we can access this Mul() method. How ? answer is using Extension method.
            // Which means we can achieve this using create method in new static class and then bind using this+Classname+like object variable. Refer "NewClass.cs"

            obj.Mul(50, 20);

            
        }
    }
}
