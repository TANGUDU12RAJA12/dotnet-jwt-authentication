using AuthenticationExample.Model;
using AutoMapper;
using AuthenticationExample.Dtos.ProductDtos;
namespace AuthenticationExample.Mappers
{
    public class ProductMapper:Profile
    {
        public ProductMapper()
        {
            CreateMap<ProductRequest, Product>().ReverseMap();
            CreateMap<Product, ProductResponse>().ReverseMap();
        }
    }
}
