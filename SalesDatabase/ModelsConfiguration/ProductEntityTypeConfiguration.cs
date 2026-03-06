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
    internal class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(e => e.ProductId);

            builder
                .Property(e => e.Name)
                .HasColumnType("nvarChar(50)");

            builder
                .Property(e => e.Quantity)
                .HasColumnType("real");

            builder
                .Property(e => e.Description)
                .HasColumnType("nvarChar(250)");


        }

    }
}
