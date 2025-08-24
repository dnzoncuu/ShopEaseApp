using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ShopEaseApp.Business.Operations.Order.Dtos
{
    public class OrderDto
    {
        public int UserId { get; set; }
        public List<OrderProductDto> Products { get; set; } = new List<OrderProductDto>();
    }
}
