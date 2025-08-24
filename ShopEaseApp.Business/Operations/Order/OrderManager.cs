using Microsoft.EntityFrameworkCore;
using ShopEaseApp.Business.Operations.Order.Dtos;
using ShopEaseApp.Business.Types;
using ShopEaseApp.Data.Entities;
using ShopEaseApp.Data.Repositories;
using ShopEaseApp.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.Order
{
    public class OrderManager : IOrderService
    {
        private readonly IRepository<OrderEntity> _orderRepository;
        private readonly IRepository<ProductEntity> _productRepository;
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        public OrderManager(IRepository<OrderEntity> orderRepository, IRepository<ProductEntity> productRepository, IUnitOfWork unitOfWork, IRepository<UserEntity> userRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _userRepository = userRepository;
        }

        public async Task<ServiceMessage> CreateOrder(OrderDto dto)
        {
            if (dto.Products == null || !dto.Products.Any())
                return new ServiceMessage { IsSuccess = false, Message = "Siparişte ürün yok" };
            var user = _userRepository.GetById(dto.UserId);
            if (user == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Kullanıcı bulunamadı"
                };
            }

            decimal totalAmount = 0;
            var orderProducts = new List<OrderProductEntity>();

            foreach (var item in dto.Products)
            {
                var product = _productRepository.GetById(item.ProductId);
                if (product == null)
                    return new ServiceMessage { IsSuccess = false, Message = $"Ürün {item.ProductId} bulunamadı" };

                if (product.StockQuantity < item.Quantity)
                    return new ServiceMessage { IsSuccess = false, Message = $"Ürün {product.ProductName} stokta yok" };

                product.StockQuantity -= item.Quantity;
                _productRepository.Update(product);

                totalAmount += product.Price * item.Quantity;

                orderProducts.Add(new OrderProductEntity
                {
                    CreatedAt = DateTime.Now,
                    ProductId = product.Id,
                    Quantity = item.Quantity
                });
            }

            var order = new OrderEntity
            {
                UserId = dto.UserId,
                OrderDate = DateTime.Now,
                TotalAmount = totalAmount,
                OrderProducts = orderProducts
            };

            _orderRepository.Add(order);


            await _unitOfWork.SaveChangesAsync();

            return new ServiceMessage { IsSuccess = true, Message = "Sipariş başarıyla oluşturuldu" };
        }

        public async Task<ServiceMessage> DeleteOrder(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order is null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Sipariş bulunamdı"
                };
            }
            _orderRepository.Delete(order);
            
                await _unitOfWork.SaveChangesAsync();
            
            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "sipariş başarılı şikilde silindi"
            };
        }

        public async Task<UserOrderDto> GetOrder(int id)
        {
            var order = await _orderRepository.GetAll(x => x.Id == id)
                .Select(x => new UserOrderDto
                {
                    OrderId = x.Id,
                    UserId = x.UserId,
                    TotalAmount = x.TotalAmount,
                    Products = x.OrderProducts.Select(x => new OrderProductDto
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity,
                    }).ToList()
                }).FirstOrDefaultAsync();

            return order;
        }

        public async Task<List<UserOrderDto>> GetOrders()
        {
            var orders = await _orderRepository.GetAll()
            .Select(x => new UserOrderDto
            {
                OrderId = x.Id,
                UserId = x.UserId,

                TotalAmount = x.TotalAmount,
                Products = x.OrderProducts.Select(x => new OrderProductDto { ProductId = x.ProductId, Quantity = x.Quantity }).ToList()
            }).ToListAsync();

            return orders;

        }

        public async Task<List<UserOrderDto>> GetUserOrder(int id)
        {
            var user = await _orderRepository.GetAll(x => x.UserId == id)
                .Select(x => new UserOrderDto
                {
                    UserId = x.UserId,
                    OrderId = x.Id,
                    TotalAmount = x.TotalAmount,
                    Products = x.OrderProducts.Select(x => new OrderProductDto
                    {
                        ProductId = x.ProductId,
                        Quantity = x.Quantity,
                    }).ToList()
                }).ToListAsync();

            return user;
        }

        public async Task<ServiceMessage> UpdateOrderProducts(OrderPatchDto dto)
        {
            var order = _orderRepository.GetAll(o => o.Id == dto.Id)
        .Include(o => o.OrderProducts)
        .FirstOrDefault();

            if (order == null)
                return new ServiceMessage { IsSuccess = false, Message = "Sipariş bulunamadı" };

            if (dto.Products == null || !dto.Products.Any())
                return new ServiceMessage { IsSuccess = false, Message = "Güncellenecek ürün yok" };

            // Eğer OrderProducts null ise boş liste atıyoruz
            if (order.OrderProducts == null)
                order.OrderProducts = new List<OrderProductEntity>();

            decimal totalAmount = 0;
            var newOrderProducts = new List<OrderProductEntity>();

            foreach (var item in dto.Products)
            {
                var product = _productRepository.GetById(item.ProductId);
                if (product == null)
                    return new ServiceMessage { IsSuccess = false, Message = $"Ürün {item.ProductId} bulunamadı" };

                // Var olan sipariş ürününü buluyoruz
                var existingOrderProduct = order.OrderProducts
                    .FirstOrDefault(x => x.ProductId == item.ProductId);

                int quantityDifference = item.Quantity - (existingOrderProduct?.Quantity ?? 0);

                if (quantityDifference > product.StockQuantity)
                    return new ServiceMessage { IsSuccess = false, Message = $"Yeterli stok yok: {product.ProductName}" };

                product.StockQuantity -= quantityDifference;
                _productRepository.Update(product);

                newOrderProducts.Add(new OrderProductEntity
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity
                });

                totalAmount += product.Price * item.Quantity;
            }

            order.OrderProducts = newOrderProducts;
            order.TotalAmount = totalAmount;

            _orderRepository.Update(order);

            
                await _unitOfWork.SaveChangesAsync();
           

            return new ServiceMessage { IsSuccess = true, Message = "Sipariş başarıyla güncellendi" };
        }
    }

}
