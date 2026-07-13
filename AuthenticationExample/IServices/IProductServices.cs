using AuthenticationExample.Dtos.ProductDtos;
using AuthenticationExample.Model;

namespace AuthenticationExample.IServices
{
    public interface IProductServices 
    {
        Task<List<ProductResponse>> GetProducts();
        Task<Product> GetProductById(int id);

        Task<string> CreateProduct(ProductRequest request);
        Task<string> UpdateProduct(int id, ProductRequest request);
        Task DeleteProduct(int id);
    }
}
