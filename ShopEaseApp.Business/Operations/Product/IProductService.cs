
using ShopEaseApp.Business.Operations.Product.Dtos;
using ShopEaseApp.Business.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.Product
{
    public interface IProductService
    {
        Task<ServiceMessage> AddProduct(AddProductDto dto);
        Task<ServiceMessage> DeleteProduct(int id);
        Task<ServiceMessage> UpdateProduct(UpdateProductDto dto);
        Task<ServiceMessage> UpdatePrice(int id,int changeby);
        Task<ProductDto> GetProduct(int id);
        Task<List<ProductDto>> GetAllProducts();
        Task<ProductDto> GetProductByName(string name);
    }
}
