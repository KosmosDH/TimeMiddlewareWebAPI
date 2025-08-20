using Microsoft.AspNetCore.Mvc;

namespace TimeMiddlewareWebAPI.Controllers
{
    [ApiController]
    [Route("/home")]
    public class HomeController : ControllerBase
    {
        public IActionResult Index()
        {
            return Content("Hello, world!");
        }
    }
}
