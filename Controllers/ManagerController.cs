using Microsoft.AspNetCore.Mvc;

namespace cmcs.Controllers
{
    public class ManagerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult FinalApprove(int id)
        {
            // Placeholder logic for final approval
            TempData["Message"] = $"Claim {id} finally approved!";
            return RedirectToAction("Index");
        }
    }
}
