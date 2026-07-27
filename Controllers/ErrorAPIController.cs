using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIExceptionEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ErrorAPIController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetError()
        {
            var context = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var errormsg = context.Error.Message;
            var stacktrace = context.Error.StackTrace;

            //store it some  where log, NLog provider. 

            return Problem("We are facing some problems, please try after some time!");
        }
    }
}
