using ECommerce.Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class APIBaseController : ControllerBase
    {
        //Generic
        public static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            if (result.IsSuccess)
            {
                return new OkObjectResult(result.data);
            }

            else
            {
                //Errors
                return ToProplem(result.Erorrs);
            }
        }

        //Void 

        public static ActionResult ToActionResult (Result result)
        {
            if (result.IsSuccess)
                return new OkResult();

            else
                return ToProplem(result.Erorrs);
        }

        //Method Errors
        protected static ObjectResult ToProplem(IReadOnlyList<Error> errors)
        {
            var FirstError = errors[0];

            var statuscode = FirstError.ErrorType switch
            {
                ErrorType.NotFound     => StatusCodes.Status404NotFound,
                ErrorType.Validation   => StatusCodes.Status400BadRequest,
                ErrorType.Conflict     => StatusCodes.Status409Conflict,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden    => StatusCodes.Status403Forbidden,

                _ => StatusCodes.Status500InternalServerError
               
            };

            var problem = new ProblemDetails()
            {
                Status = statuscode,
                Title = FirstError.code,
                Detail = FirstError.Description,
                Extensions = { ["Error"] = errors }
            };
            return new OkObjectResult(problem) { StatusCode = statuscode };
        }

    }
}
