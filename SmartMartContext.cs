using Microsoft.EntityFrameworkCore;
using SmartMartInventory.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SmartMartInventory
{
    public class SmartMartContext : DbContext
    {
        public SmartMartContext(DbContextOptions<SmartMartContext> options): base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<SalesRecord> SalesRecords { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, Name = "Aisha Khan", City = "Karachi" },
                new Customer { CustomerId = 2, Name = "Bilal Ahmed", City = "Lahore" },
                new Customer { CustomerId = 3, Name = "Sana Malik", City = "Islamabad" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, ProductName = "Milk 1L", Category = "Dairy" },
                new Product { ProductId = 2, ProductName = "Bread Loaf", Category = "Bakery" },
                new Product { ProductId = 3, ProductName = "Sugar 1kg", Category = "Grocery" },
                new Product { ProductId = 4, ProductName = "Tea 250g", Category = "Beverage" }
            );

            modelBuilder.Entity<SalesRecord>().HasData(
                new SalesRecord { SaleId = 1, CustomerId = 1, ProductId = 1, SaleDate = new DateTime(2025, 1, 10) },
                new SalesRecord { SaleId = 2, CustomerId = 1, ProductId = 3, SaleDate = new DateTime(2025, 1, 12) },
                new SalesRecord { SaleId = 3, CustomerId = 2, ProductId = 2, SaleDate = new DateTime(2025, 2, 5) },
                new SalesRecord { SaleId = 4, CustomerId = 2, ProductId = 4, SaleDate = new DateTime(2025, 2, 7) },
                new SalesRecord { SaleId = 5, CustomerId = 1, ProductId = 2, SaleDate = new DateTime(2025, 3, 1) }
            );
        }
    }

}
