using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs;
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

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(CancellationToken ct)
        {
            var result = await _productsService.GetAllProductsAsync(ct);
            return ToActionResult(result);

        }



        //Get Product By Id :
        //Get ::BaseURl /api.Products/{id}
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
