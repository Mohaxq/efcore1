using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using efcoreITI.models;

namespace efcoreITI.dbcontext
{
    internal class ITIdbcontext : DbContext
    {
        override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.;Database = ITI;Trusted_Connection=True;TrustServerCertificate = True");
        }
        public DbSet<Students> Students { get; set; }
        public DbSet<Departments> Departments { get; set; }
        public DbSet<Instructors> Instructors { get; set; }
        public DbSet<Courses> Courses { get; set; }
        public DbSet<Topics> Topics { get; set; }
        public DbSet<Stud_course> Stud_Courses { get; set; }
        public DbSet<Course_Instructor> Course_Instructors { get; set; }
    }
}
