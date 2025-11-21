using Microsoft.AspNetCore.Mvc;
using cmcs.Models;
using System.Linq;
using System.Collections.Generic;

namespace cmcs.Controllers
{
    public class HRController : Controller
    {
        // Use the public static list from ClaimController
        private List<ClaimModel> claims => ClaimController.claims;

        // VIEW CLAIMS THAT ARE FULLY APPROVED (Manager)
        public IActionResult Index()
        {
            var approvedClaims = claims
                .Where(c => c.Status == "Approved by Manager")
                .OrderBy(c => c.LecturerName)
                .ToList();

            return View(approvedClaims);
        }

        // VIEW FULL CLAIM DETAILS
        public IActionResult Review(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            // AUTO-CALCULATE TOTAL (in case Coordinator/Manager missed something)
            ViewBag.AutoTotal = claim.HoursWorked * claim.HourlyRate;

            return View(claim);
        }

        // MARK AS PAID
        public IActionResult Pay(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            claim.Status = "Paid";

            return RedirectToAction("Index");
        }

        // FLAG CLAIM AS SUSPICIOUS OR INCORRECT
        public IActionResult Flag(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim == null) return NotFound();

            claim.Status = "Flagged – HR Review Needed";

            return RedirectToAction("Index");
        }

        // LECTURER SUMMARY LIST
        public IActionResult Summary()
        {
            var summaries = claims
                .GroupBy(c => c.LecturerName)
                .Select(group => new
                {
                    Lecturer = group.Key,
                    ClaimsCount = group.Count(),
                    TotalPaid = group.Where(c => c.Status == "Paid")
                                     .Sum(c => c.HoursWorked * c.HourlyRate)
                })
                .OrderByDescending(x => x.TotalPaid)
                .ToList();

            return View(summaries);
        }
    }
}
