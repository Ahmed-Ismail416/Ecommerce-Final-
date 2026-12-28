using Application.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        protected static ActionResult<T> ToActionResult<T>(Result<T> result)
        {
            //success 
            if(result.IsSuccess)
                return new OkObjectResult(result.data);

            //failure
            return ToProblem(result.Errors);

        }

        protected static ActionResult ToActionResult(Result result)
        {
            //success 
            if (result.IsSuccess)
                return new OkResult();
            //failure
            return ToProblem(result.Errors);
        }
        
        protected static ObjectResult ToProblem(IReadOnlyList<Error> errors)
        {
            var probelm = new ProblemDetails
            {
                Status = errors[0].type switch
                {
                    ErrorType.NotFound => StatusCodes.Status404NotFound,
                    ErrorType.Validation => StatusCodes.Status400BadRequest,
                    ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                    ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                    ErrorType.Conflict => StatusCodes.Status409Conflict,
                    ErrorType.InternalServerError => StatusCodes.Status500InternalServerError,
                    ErrorType.BadRequest => StatusCodes.Status400BadRequest,
                    _ => StatusCodes.Status500InternalServerError
                },
                Title = errors[0].code,
                Detail = errors[0].message,
                Extensions = { ["errors"] = errors }
            };
            return new ObjectResult(probelm)
            {
                StatusCode = probelm.Status
            };


        }
        public static string GetEmailFromToken(HttpContext httpContext)
        {
            var emailClaim = httpContext.User.FindFirstValue(ClaimTypes.Email);
            return emailClaim ?? throw new UnauthorizedAccessException("No Email Claim Found");
        }
    }
}
