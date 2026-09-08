using API.Errors;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("Error/{statusCode}")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public class ErrorController : BaseApiController
    {        
        public IActionResult Index(int statusCode)
        {
            return new ObjectResult(new ApiResponse(statusCode));
        }
    }
}
