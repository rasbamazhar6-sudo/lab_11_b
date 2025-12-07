using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartMartInventory.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }            
        public string Name { get; set; } = null!;
        public string City { get; set; } = null!;

        public ICollection<SalesRecord> SalesRecords { get; set; } = new List<SalesRecord>();
    }

}
