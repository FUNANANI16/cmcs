using Microsoft.AspNetCore.Mvc;
using cmcs.Models;
using System.Linq;

namespace cmcs.Controllers
{
    public class ApprovalController : Controller
    {
        // Using the static list from ClaimController
        private static readonly List<ClaimModel> claims = ClaimController.claims;

        // GET: /Approval
        public IActionResult Index()
        {
            // Show only claims that are pending
            var pendingClaims = claims.Where(c => c.Status == "Pending").ToList();
            return View(pendingClaims);
        }

        // POST: /Approval/Approve/5
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Approved";
            }
            return RedirectToAction("Index");
        }

        // POST: /Approval/Reject/5
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Rejected";
            }
            return RedirectToAction("Index");
        }
    }
}


