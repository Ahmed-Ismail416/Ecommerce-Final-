using API.Filters;
using Application.Common;
using Application.Contracts.Products;
using Application.Dtos;
using Application.Dtos.Products;
using Application.Dtos.ProductsDtos;
using Application.Dtos.ProductsDTtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Products
{
    public class ProductController(IProductServices productServices) : ApiBaseController
    {
        //Get All Products
        [Authorize]
        [HttpGet]
        [RedisCache(90)]
        public async Task<ActionResult<StandardResponse<ProductDto>>> GetAllProductAsync([FromQuery]ProductQueryParams param,CancellationToken ct)
        {
            var result = await productServices.GetAllProductsAsync(param,ct);
            return ToActionResult(result);
        
            
        }
        //Get Product By Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto?>> GetProductByIdAsync(int id, CancellationToken ct)
        {
            var result = await productServices.GetProductByIdAsync(id, ct);
            return ToActionResult(result);
        }
        //Get All Brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct)
        {
            var result = await productServices.GetAllBrandsAsync(ct);
            return ToActionResult(result);
        }
        //Get All Types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypesAysnc(CancellationToken ct)
        {
            var result = await productServices.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
    }
}
