using AutomatedDatabaseMigration.Models.Context_Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomatedDatabaseMigration
{   ///<summary>
    /// This Project just to practice the how to create the migration.
    ///</summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new MainContext())
            {
                context.Database.CreateIfNotExists(); // Forces DB creation
                Console.WriteLine(context.Database.Connection.ConnectionString);
            }

        }
    }
}
