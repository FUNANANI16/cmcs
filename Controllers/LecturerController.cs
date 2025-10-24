using Microsoft.AspNetCore.Mvc;

namespace cmcs.Controllers
{
    public class LecturerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

