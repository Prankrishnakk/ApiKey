namespace ApiKeyTest.Context
{
    using ApiKeyTest.Model;
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;

    namespace SalaryAPI.Data
    {
        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options) { }

            public DbSet<Employee> Employees { get; set; }
        }
    }

}
