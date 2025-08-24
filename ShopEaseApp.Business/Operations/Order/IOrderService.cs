using ShopEaseApp.Business.Operations.Order.Dtos;
using ShopEaseApp.Business.Types;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.Order
{
    public interface IOrderService
    {
        Task<ServiceMessage> CreateOrder(OrderDto dto);
        Task<List<UserOrderDto>> GetUserOrder(int id);
        Task<ServiceMessage> DeleteOrder(int id);
        Task<ServiceMessage> UpdateOrderProducts(OrderPatchDto dto);
        Task<List<UserOrderDto>> GetOrders();
        Task<UserOrderDto> GetOrder(int id);
    }
}
