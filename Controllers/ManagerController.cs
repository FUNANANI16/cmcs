using Microsoft.AspNetCore.Mvc;
using cmcs.Models;
using System.Linq;

namespace cmcs.Controllers
{
    public class ManagerController : Controller
    {
        
        private static readonly List<ClaimModel> claims = ClaimController.claims;

        public IActionResult FinalApprove()
        {
            var pendingClaims = claims
                .Where(c => c.Status == "Approved") // Only coordinator-approved claims
                .ToList();
            return View(pendingClaims);
        }

        [HttpPost]
        public IActionResult ManagerApprove(int id, string comment)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Approved by Manager";
                claim.ManagerComment = comment;
            }
            return RedirectToAction("FinalApprove");
        }

        [HttpPost]
        public IActionResult ManagerReject(int id, string comment)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
            {
                claim.Status = "Rejected by Manager";
                claim.ManagerComment = comment;
            }
            return RedirectToAction("FinalApprove");
        }
    }
}

