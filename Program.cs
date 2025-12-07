using Microsoft.EntityFrameworkCore;

namespace SmartMartInventory
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var connectionString = @"Server=.\SQLEXPRESS;Database=SmartMartDb;Trusted_Connection=True;Trust Server Certificate=True";
            var optionsBuilder = new DbContextOptionsBuilder<SmartMartContext>();
            optionsBuilder.UseSqlServer(connectionString);

            using (var ctx = new SmartMartContext(optionsBuilder.Options))
            {
                ctx.Database.Migrate();
            }

            Application.Run(new Form1(optionsBuilder.Options));

        }
    }
}