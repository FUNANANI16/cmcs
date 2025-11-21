using Microsoft.AspNetCore.Mvc;
using cmcs.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace cmcs.Controllers
{
    public class ClaimController : Controller
    {
       
        public static List<ClaimModel> claims = new List<ClaimModel>();

        private readonly string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

        public ClaimController()
        {
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
        }

[HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(ClaimModel claim, IFormFile document)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    ViewBag.Message = "Please correct the errors before submitting.";
                    return View(claim);
                }

                // Auto-increment Id
                claim.Id = claims.Count > 0 ? claims.Max(c => c.Id) + 1 : 1;

                // Auto-calculate TotalAmount
                claim.TotalAmount = claim.HoursWorked * claim.HourlyRate;

                // Handle file upload
                if (document != null && document.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".docx", ".xlsx" };
                    var extension = Path.GetExtension(document.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("DocumentPath", "Invalid file type. Only PDF, DOCX, XLSX allowed.");
                        return View(claim);
                    }

                    if (document.Length > 5 * 1024 * 1024) // 5MB limit
                    {
                        ModelState.AddModelError("DocumentPath", "File size exceeds 5MB limit.");
                        return View(claim);
                    }

                    string fileName = Path.GetFileName(document.FileName);
                    string filePath = Path.Combine(uploadFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                        document.CopyTo(stream);

                    claim.DocumentPath = $"/uploads/{fileName}";
                }

                claims.Add(claim);
                TempData["Message"] = "Claim submitted successfully!";
                return RedirectToAction("Track");
            }
            catch (Exception ex)
            {
                ViewBag.Message = $"An unexpected error occurred: {ex.Message}";
                return View(claim);
            }
        }

        public IActionResult Track() => View(claims);

        public IActionResult Review()
        {
            var pendingClaims = claims.Where(c => c.Status == "Pending").ToList();
            return View(pendingClaims);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
                claim.Status = "Approved";

            return RedirectToAction("Review");
        }

        [HttpPost]
        public IActionResult Reject(int id)
        {
            var claim = claims.FirstOrDefault(c => c.Id == id);
            if (claim != null)
                claim.Status = "Rejected";

            return RedirectToAction("Review");
        }
        public IActionResult Index()
        {
            return View(claims);
        }

    }
}

