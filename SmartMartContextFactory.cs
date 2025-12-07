using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMartInventory
{
    public class SmartMartContextFactory : IDesignTimeDbContextFactory<SmartMartContext>
    {
        public SmartMartContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SmartMartContext>();

            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=SmartMartDb;Trusted_Connection=True;Trust Server Certificate=True"
            );

            return new SmartMartContext(optionsBuilder.Options);
        }
    }
}
