using Microsoft.AspNetCore.Mvc;
using cmcs.Models;
using System.Linq;
using System.Collections.Generic;

namespace cmcs.Controllers
{
    public class CoordinatorController : Controller
    {
        // Use the same static list from ClaimController
        private static List<ClaimModel> claims = ClaimController.claims;

        // VIEW ALL SUBMITTED CLAIMS
        public IActionResult Index()
        {
            return View(claims);
        }

        // VIEW DETAILS & AUTO-VERIFICATION
        public IActionResult Review(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            // AUTOMATED VERIFICATION RULES
            ViewBag.IsValid =
                claim.HoursWorked > 0 &&
                claim.HoursWorked <= 200 &&
                claim.HourlyRate >= 50 &&
                claim.HourlyRate <= 1000 &&
                claim.TotalAmount == claim.HoursWorked * claim.HourlyRate;

            return View(claim);
        }

        // APPROVE
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Approved by Coordinator";
            }
            return RedirectToAction("Index");
        }

        // REJECT
        [HttpPost]
        public IActionResult Reject(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Rejected by Coordinator";
            }
            return RedirectToAction("Index");
        }
    }
}
