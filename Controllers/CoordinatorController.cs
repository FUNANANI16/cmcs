using Microsoft.AspNetCore.Mvc;

namespace cmcs.Controllers
{
    public class CoordinatorController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Approve(int id)
        {
            // Placeholder logic for approving a claim
            TempData["Message"] = $"Claim {id} approved!";
            return RedirectToAction("Index");
        }

        public IActionResult Reject(int id)
        {
            // Placeholder logic for rejecting a claim
            TempData["Message"] = $"Claim {id} rejected!";
            return RedirectToAction("Index");
        }
    }
}
