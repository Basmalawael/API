using ECommerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using System.Text;

namespace API.Attribute
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSecond;
        public RedisCacheAttribute(int durationInSecond = 60)
        {
            _durationInSecond = durationInSecond;
        }

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            #region
            // URL : http://localhost:3000/api/Products
            // URL : http://localhost:3000/api/Products/2   // ID 
            // URL : http://localhost:3000/api/Products/ProductType=3
            // URL : http://localhost:3000/api/ProductsProductBrand=4

            //Get All Products : BaseURL/api/Products
            //Get All Products : BaseURL/api/Products/ProductBrand=1&ProductType=2

            // cacheKey =  http://localhost:3000/api/Products 
            #endregion


            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            // If data Exists in Cache  => Get Data From Caching + Skip EndPoint :

            var cacheKey = CreateCacheKey(context.HttpContext.Request);

            var data = await cacheService.GetDataAysnc(cacheKey);

            if (!string.IsNullOrEmpty(data)) // في داتا 
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }


            //if Data Not Exists in Cache => Execute EndPoint + Storing Result in Cache [StatusCode = 200K , Data]

            var executeContent = await next.Invoke();

            if(executeContent.Result is OkObjectResult { Value : not null} ok)
            {
                await cacheService.SetDataAysnc(cacheKey , ok.Value , TimeSpan.FromSeconds(90));
            }
        }


        // Helper Method :

        private static string CreateCacheKey(HttpRequest request)
        {

            var key = new StringBuilder();

             key.Append(request.Path);

            // BaseURL : api/Products 

            //Specification :
            if (request.Query.Any())
            {
                key.Append('?');
                // BaseURL : api/Product ? 

                foreach (var (k, v) in request.Query.OrderBy(X => X.Key))
                {
                    //BaseURL : api/Product ? BrandId = 3 &
                    key.Append(k).Append('=').Append(v).Append('&');
                    
                    
                }
            }
            return key.ToString();
          
        }
    }
}
