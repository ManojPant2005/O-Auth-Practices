using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Web.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
