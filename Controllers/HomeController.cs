using Microsoft.AspNetCore.Mvc;

namespace JuiFoundation.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult About() => View();
    }
}