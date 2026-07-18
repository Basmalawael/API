using API.Attribute;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
  
    public class ProductsController : APIBaseController
    {
        #region Connection:
        private readonly IProductsService _productsService;

        public ProductsController(IProductsService productsService)
        {
           _productsService = productsService;
        }
        #endregion


        // Get All Products 
        //Action Result Because Return Json :

        //Get :: BasURL /api/Products 

        //  1 Controller  2 IProductService 
        [HttpGet]
        [RedisCache(90)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery]ProductqueryParams queryPrams,CancellationToken ct)
        {
            var result = await _productsService.GetAllProductsAsync(queryPrams, ct);
            return ToActionResult(result);

        }



        //Get Product By Id :
        //Get ::BaseURl /api.Products/{id}
        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProductById(int id , CancellationToken ct)
        {
            var result = await _productsService.GetProductByIdAsync(id, ct);
            return ToActionResult(result);
        }




        //Get :: BasURL /api/ P roducts /brands
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>>GetAllBrands(CancellationToken ct)
        {
            var brands = await _productsService.GetAllBrandsAsync(ct);
            return ToActionResult(brands);
        }




        //Get :: BasURL /api/Products/ types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            var types = await _productsService.GetAllTypesAsync(ct);
            return ToActionResult(types);
        }



    }
}
