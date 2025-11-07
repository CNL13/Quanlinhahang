using Microsoft.AspNetCore.Mvc;

namespace Quanlinhahang.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
