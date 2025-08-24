using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Data.Entities
{
    public class OrderProductEntity:BaseEntity
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        public OrderEntity Order { get; set; }
        public ProductEntity Product { get; set; }

        public int Quantity { get; set; }
    }
    public class OrderProductConfiguration : BaseConfiguration<OrderProductEntity>
    {
        public override void Configure(EntityTypeBuilder<OrderProductEntity> builder)
        {
            base.Configure(builder);

            builder.Ignore(x => x.Id);
            builder.Property(op => op.Quantity)
            .IsRequired();

            builder.HasKey(op => new {op.OrderId,op.ProductId});
        }
    }
}
