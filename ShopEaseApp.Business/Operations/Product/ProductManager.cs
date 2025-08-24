using Microsoft.EntityFrameworkCore;
using ShopEaseApp.Business.Operations.Product.Dtos;
using ShopEaseApp.Business.Types;
using ShopEaseApp.Data.Entities;
using ShopEaseApp.Data.Repositories;
using ShopEaseApp.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.Product
{
    public class ProductManager : IProductService
    {
        private readonly IRepository<ProductEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;
        public ProductManager(IRepository<ProductEntity> repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<ServiceMessage> AddProduct(AddProductDto dto)
        {
            var hasProduct = _repository.GetAll(x => x.ProductName.ToLower() == dto.ProductName.ToLower()).Any();
            if (hasProduct)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Bu ürün zaten kayıtlı"
                };
            }

            var productEntity = new ProductEntity
            {
                ProductName = dto.ProductName,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
            };

            _repository.Add(productEntity);
             await _unitOfWork.SaveChangesAsync();
            

            return new ServiceMessage { IsSuccess = true, Message = "Ürün başarıyla eklendi" };

        }

        public async Task<ServiceMessage> DeleteProduct(int id)
        {
            var product = _repository.GetById(id);
            if (product == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Ürün bulunamadı"
                };
            }
            _repository.Delete(product);
            
             await _unitOfWork.SaveChangesAsync();
            
            
            return new ServiceMessage { IsSuccess = true, Message = "Ürün başarıyla silindi" };
        }

        public async Task<List<ProductDto>> GetAllProducts()
        {
            var products= await _repository.GetAll()
                .Select(x=> new ProductDto
                {
                    Id = x.Id,
                    ProductName = x.ProductName,
                    Price = x.Price,
                    StockQuantity = x.StockQuantity,
                }).ToListAsync();

            return  products;
        }

        public async Task<ProductDto> GetProduct(int id)
        {
            var dto = _repository.GetAll(x => x.Id == id)
                .Select(x => new ProductDto
                {
                    Id = x.Id,
                    ProductName = x.ProductName,
                    Price = x.Price,
                    StockQuantity = x.StockQuantity,
                }).FirstOrDefault();
            return dto;
        }

        public async Task<ProductDto> GetProductByName(string name)
        {
            var dto = await _repository.GetAll(x => x.ProductName.ToLower() == name.ToLower())
           .Select(x => new ProductDto
           {
               Id = x.Id,
               ProductName = x.ProductName,
               Price = x.Price,
               StockQuantity = x.StockQuantity,
           }).FirstOrDefaultAsync();

            return dto;
        }

        public async Task<ServiceMessage> UpdatePrice(int id,int changeby)
        {
            var product = _repository.GetById(id);
            if (product is null)
            {
                return new ServiceMessage { IsSuccess = false, Message = "Ürün bulunamadı" };
            }
            product.Price = changeby;
            _repository.Update(product);
            
               await  _unitOfWork.SaveChangesAsync();
           
            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "Ürün fiyatı başarıyla güncellendi"
            };

        }

        public async Task<ServiceMessage> UpdateProduct(UpdateProductDto dto)
        {
            var entity = _repository.GetById(dto.Id);
            if (entity == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Ürün bulunamadı "
                };
            }



            entity.ProductName = dto.ProductName;
            entity.Price = dto.Price;
            entity.StockQuantity = dto.StockQuantity;
            _repository.Update(entity);
            
                await _unitOfWork.SaveChangesAsync();
            

            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "Ürün başarıyla güncellendi"
            };
        }
    }
}
