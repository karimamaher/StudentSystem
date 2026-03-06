using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesDatabase.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesDatabase.ModelsConfiguration
{
    internal class SaleEntityTypeConfiguration:IEntityTypeConfiguration<Sale>
    {
      public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.HasKey(e => e.SaleId);
            builder
         .Property(e => e.Date)
         .HasDefaultValueSql("GETDATE()");

        }
    }
}
