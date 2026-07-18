using ECommerce.Domin.Entities.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Configration
{
    public class OrderConfigration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(o => o.Items)
                    .WithOne();

            builder.Property(o => o.SubTotal).HasColumnType("decimal(8,2)");

            builder.OwnsOne(o=> o.ShippingAddress , address =>
            {
                address.Property(X => X.FirstName).HasMaxLength(50);
                address.Property(X => X.LastName).HasMaxLength(50);
                address.Property(X => X.City).HasMaxLength(50);
                address.Property(X => X.street).HasMaxLength(50);
                address.Property(X => X.Country).HasMaxLength(50);
            });

            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50); 
        }
    }
}
