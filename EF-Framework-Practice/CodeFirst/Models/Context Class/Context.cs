using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CodeFirst.Models.Entities;

namespace CodeFirst.Models
{
    internal class Context : DbContext
    {
        //Constructor for DB creation
        public Context() :base("EF_Demo") 
        {
            Database.SetInitializer(new DropCreateDatabaseAlways<Context>());
        }

        //Entities - tables
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }

        //Fluent API configuration
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasRequired(d => d.Department)
                .WithMany(s => s.Students)
                .HasForeignKey(d => d.DepartmentID);


            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students)
                .Map(cs =>
                {
                    cs.ToTable("StudentCourses");
                    cs.MapLeftKey("StudentId");
                    cs.MapRightKey("CourseId");
                });
        }


    }
}
