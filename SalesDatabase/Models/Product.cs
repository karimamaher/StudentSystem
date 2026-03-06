using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase.Models
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Quantity { get; set; }

        public decimal Price { get; set; }
        public string Description { get; set; } = "No description";

        public List<Sale> Sales { get; set; } = [];


    }
}
