using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase.Models
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        public string Name { get; set; } = string.Empty;
     
        public string Email { get; set; }

        public string CreaditCardNumber { get; set; }
        public List<Sale> Sales { get; set; } = [];
    }
}
