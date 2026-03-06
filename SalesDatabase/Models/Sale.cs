using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase.Models
{
    internal class Sale
    {
        public int SaleId { get; set; }
        public DateTime Date { get; set; } 

        public Product Product  { get; set; }
        public Customer Customer { get; set; }
        public Store Store { get; set; }
    }
}
