using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Persistence.Data.Configurations.OrderTabelsConfigurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.OwnsOne(o => o.ShipingAddress);

            builder.Property(p => p.SubTotal).HasColumnType("decimal(18,2)");

            builder.HasOne(d => d.deliveryMethod)
                .WithMany()
                .HasForeignKey(d => d.deliveryMethodId);

            builder.HasMany(i => i.Items)
                .WithOne();


        }
    }
}
