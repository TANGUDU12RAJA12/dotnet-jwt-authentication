using AuthenticationExample.Dtos.ProductDtos;
using AuthenticationExample.Model;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationExample.IServices.Services.ProductServices
{
    public class ProductServices : IProductServices
    {
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _context;
        
        public ProductServices(ApplicationDbContext context ,IMapper mapper){
        
            _mapper = mapper;
            _context = context;
        }

        public async  Task<string> CreateProduct(ProductRequest request)
        {
            try
            {
                if (request == null)
                    return "Request cannot be null.";

                var product =  _mapper.Map<Product>(request);
                await _context.Product.AddAsync(product);
                await _context.SaveChangesAsync();

                return "Product created successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
            
        

        public async Task DeleteProduct(int id)
        {
            try
            {
                if(id <= 0)
                    throw new Exception("Invalid product ID.");
                var product =  await _context.Product.FirstOrDefaultAsync(p => p.Id == id);
                if (product == null)
                    throw new Exception("Product not found.");

                _context.Product.Remove(product);
                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Product> GetProductById(int id)
        {
            
            var product = await _context.Product.FindAsync(id);
            if (product == null)
                throw new Exception("Product not found.");

            return _mapper.Map<Product>(product);
        }

        public async Task<List<ProductResponse>> GetProducts()
        {
            var products = await _context.Product.ToListAsync();

            return _mapper.Map<List<ProductResponse>>(products);
        }
        public async Task<string> UpdateProduct(int id, ProductRequest request)
        {
            try
            {
                if (id <= 0)
                {
                    return "Invalid product ID.";
                }

                if (request == null)
                {
                    return "Request cannot be null.";
                }

                var productDetails = await _context.Product
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (productDetails == null)
                {
                    return "Product not found.";
                }

                // Using AutoMapper
                _mapper.Map(request, productDetails);

                // Or manually:
                // productDetails.Name = request.Name;
                // productDetails.Price = request.Price;
                // productDetails.Description = request.Description;

                await _context.SaveChangesAsync();

                return "Product updated successfully.";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


    }
}
