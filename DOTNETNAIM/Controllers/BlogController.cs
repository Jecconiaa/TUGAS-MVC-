using Microsoft.AspNetCore.Mvc;

namespace DOTNETNAIM.Controllers
{
    public class BlogController : Controller
    {
        [Route("my-blog")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
