
using Microsoft.AspNetCore.Mvc;

namespace Travel_Mate.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
