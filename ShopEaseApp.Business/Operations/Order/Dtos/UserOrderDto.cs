using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.Order.Dtos
{
    public class UserOrderDto
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }

        public decimal TotalAmount { get; set; }
        public List<OrderProductDto> Products { get; set; }=new List<OrderProductDto>();
    }
}
