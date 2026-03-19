using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Persistence.Data.Configurations
{
    public class ProductConfigrations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property( p => p.Name ).HasColumnType("varchar").HasMaxLength(256);
            builder.Property( p => p.Description ).HasColumnType("varchar").HasMaxLength(512);
            builder.Property( p => p.PictureUrl ).HasColumnType("varchar").HasMaxLength(256);
            builder.Property(p => p.Price).HasColumnType("decimal(18,2)");

            builder.HasOne(b => b.Brand)
                .WithMany()
                .HasForeignKey(b => b.BrandId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(t => t.Type)
                .WithMany()
                .HasForeignKey(t => t.TypeId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
