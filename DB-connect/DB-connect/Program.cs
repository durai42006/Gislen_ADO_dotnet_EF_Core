using _14_08_2025__DataAdapter_Concepts_.dbPath;
using System.Configuration;
public class Program
{
    static void Main()
    {
        Console.WriteLine("Started");
        string connStrign = db_Path.Main();
        Console.WriteLine(connStrign);
    }
}