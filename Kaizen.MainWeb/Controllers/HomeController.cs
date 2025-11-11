using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Kaizen.MainWeb.Controllers
{
    [Route("api/home")]
    [ApiController]
    public class HomeController : Controller
    {
        public IActionResult Get()
        {
            var value = new { id = 1 };
            return Ok(value);
        }
    }
}
