using System.Configuration;
using Microsoft.Data.SqlClient;
using Sql_Server_Operations.Code_Files;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Method called at main !");
        Display_data.DisplayTableData();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}