using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EmployeeManagment
{
    public class EmployeeContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }

        // Option 1: configure here (simple for desktop app)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // LocalDB connection string - database will be created automatically
                optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=EmployeeDB;Trusted_Connection=True;");
            }
        }
    }
}
