using Microsoft.AspNetCore.Mvc;

namespace C48MVCSession01.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Error() => View();
    }
}
