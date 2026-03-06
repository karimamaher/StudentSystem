using Microsoft.EntityFrameworkCore;
using SalesDatabase.Models;
using SalesDatabase.ModelsConfiguration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase.Data
{
    internal class SalesContext : DbContext
    {
        public DbSet<Product> Products  { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Sale> Sales { get; set; }
       

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer(connectionString: "Data Source=(localdb)\\ProjectModels;Initial Catalog=SalesTask;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CustomerEntityTypeConfiguration).Assembly);
        }
    }
}
