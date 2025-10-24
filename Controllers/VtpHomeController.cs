using Microsoft.AspNetCore.Mvc;

namespace vtp_231230865_de02.Controllers
{
    public class VtpHomeController : Controller
    {
        // GET: /VtpHome
        public IActionResult Index()
        {
            ViewData["Title"] = "VtpHome";
            return View();
        }

        // GET: /VtpHome/About (ví dụ thêm trang About)
        public IActionResult About()
        {
            ViewData["Title"] = "About VtpHome";
            return View();
        }
    }
}
