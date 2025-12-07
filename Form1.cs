using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace SmartMartInventory
{
    public partial class Form1 : Form
    {
        private readonly DbContextOptions<SmartMartContext>? _options;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(DbContextOptions<SmartMartContext> options) : this()
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (_options == null) return;
            using (var context = new SmartMartContext(_options))
            {
                var data = from c in context.Customers
                           join s in context.SalesRecords on c.CustomerId equals s.CustomerId
                           join p in context.Products on s.ProductId equals p.ProductId
                           select new
                           {
                               CustomerName = c.Name,
                               City = c.City,
                               ProductName = p.ProductName,
                               SaleDate = s.SaleDate
                           };

                dataGridView1.DataSource = data.ToList();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_options == null) return;
            using (var context = new SmartMartContext(_options))
            {
                var data = from c in context.Customers
                           join s in context.SalesRecords
                           on c.CustomerId equals s.CustomerId into temp
                           from sub in temp.DefaultIfEmpty()
                           select new
                           {
                               CustomerName = c.Name,
                               City = c.City,
                               ProductName = sub == null ? "No Purchase" :
                                   context.Products
                                   .Where(p => p.ProductId == sub.ProductId)
                                   .Select(p => p.ProductName)
                                   .FirstOrDefault()
                           };

                dataGridView1.DataSource = data.ToList();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_options == null) return;
            using (var context = new SmartMartContext(_options))
            {
                var data = from c in context.Customers
                           join s in context.SalesRecords
                           on c.CustomerId equals s.CustomerId into salesGroup
                           select new
                           {
                               CustomerName = c.Name,
                               TotalPurchasedProducts = salesGroup.Count()
                           };

                dataGridView1.DataSource = data.ToList();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_options == null) return;
            using (var context = new SmartMartContext(_options))
            {
                var data = from p in context.Products
                           join s in context.SalesRecords
                           on p.ProductId equals s.ProductId
                           group s by p.Category into g
                           select new
                           {
                               Category = g.Key,
                               TotalSales = g.Count()
                           };

                dataGridView1.DataSource = data.ToList();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
