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
    public class DelivaryMethodConfigration : IEntityTypeConfiguration<DelivaryMethod>
    {
     

        public void Configure(EntityTypeBuilder<DelivaryMethod> builder)
        {
            builder.Property(o => o.Price).HasColumnType("decimal(8,2)");
            builder.Property(o => o.ShortName).HasMaxLength(50);
            builder.Property(o => o.Description).HasMaxLength(100);
            builder.Property(o => o.DelivaryTime).HasMaxLength(50);
        }
    }
}
