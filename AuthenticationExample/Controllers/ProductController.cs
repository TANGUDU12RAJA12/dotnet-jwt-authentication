using AuthenticationExample.Dtos.ProductDtos;
using AuthenticationExample.IServices;
using AuthenticationExample.IServices.Services.ProductServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace AuthenticationExample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles ="Admin , Manager ")]
    public class ProductController : ControllerBase
    {
        private readonly IProductServices _productServices;

        public ProductController(IProductServices productServices)
        {
            _productServices = productServices;
        }

        [HttpPost("CreateProduct")]
        public async Task<IActionResult> Create(ProductRequest productRequset)
        {
            var product = await _productServices.CreateProduct(productRequset);

            if (product.IsNullOrEmpty())
            {
                return NotFound("Faild to Register....");
            }
            return Ok("SuccessFully Registerd...");
        }


        [HttpGet("GetProductDetails")]

        public async Task<IActionResult> GetAll()
        {
            var productdetails = await _productServices.GetProducts();
            if (productdetails.Count() > 0)
            {
                return Ok(productdetails);
            }
            return BadRequest("No Details Available...");
        }



        [HttpGet("GetById")]

        public async Task<IActionResult> GetById(int id )
        {


            var productdetails = await _productServices.GetProductById(id);
            if (productdetails != null)
            {
                return Ok(productdetails);
            }
            return BadRequest("No Details Available...");
        }



        [HttpPut("UpdateProduct")]

        public async Task<ActionResult> Update(int id , ProductRequest product)
        {
            var products = await _productServices.UpdateProduct(id, product);
            if (products.IsNullOrEmpty())
            {
                return BadRequest("No Item Available...");
            }
            return Ok(products);
        }

        [HttpDelete("DeleteProduct")]
        public async Task<ActionResult> Delete(int id)
        {
            if(id != 0) 
            { 
               
                await _productServices.DeleteProduct(id);
                return Ok("Data SuccessFully Deleted");

            }
            return BadRequest("Please Prvide Valide Product Id...");
        }
    }
}
