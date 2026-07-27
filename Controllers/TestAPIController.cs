using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIExceptionEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestAPIController : ControllerBase
    {

        [HttpGet("{a}/{b}")]
        public int DivNum(int a, int b)
        {
            return a / b;
        }
    }
}
