using Microsoft.AspNetCore.Mvc.Filters;
using Application.Contracts;
using System.Text;
using Microsoft.AspNetCore.Mvc;
namespace API.Filters
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int durationInSeconds;

        public RedisCacheAttribute(int durationInSeconds)
        {
            this.durationInSeconds = durationInSeconds;
        }
        
        
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            
            //Get CacheService from The container
            var cacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();

            //if Data Exist in the Cache, return data and Skipt the Endipoind, 
            var cacheKey = Createkey(context.HttpContext.Request);
            var data = await cacheService.GetDataAsync(cacheKey);

            if(!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;

            }


            //if Data Doesnt Exis , Execude endpoint and store the data

            var executedContext = await next.Invoke();
            if(executedContext.Result is OkObjectResult { Value: not null} ok)
            {
                await cacheService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromDays(durationInSeconds));
            }
            

             
        }
        
        
        
        public static string Createkey(HttpRequest request)
        {
            var key = new StringBuilder();
            key.Append(request.Path);
            if(request.Query.Any())
            {
                key.Append("?");
                foreach (var (k,v) in request.Query.OrderBy(a => a.Key))
                {
                    key.Append(k).Append("=").Append(v);   
                }
            }
            return key.ToString();


        }
      

    }
}
