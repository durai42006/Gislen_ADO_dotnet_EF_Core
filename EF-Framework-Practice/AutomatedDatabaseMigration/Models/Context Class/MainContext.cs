using AutomatedDatabaseMigration.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomatedDatabaseMigration.Models.Context_Class
{
    public class MainContext : DbContext
    {
        public MainContext():base("EF_Demo_new") 
        {
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<MainContext, Migrations.Configuration>());
        }   

        public DbSet<Student> Students { get; set; }
        public DbSet<Standard> Standards { get; set; }
    }
}
