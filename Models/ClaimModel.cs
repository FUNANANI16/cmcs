using System.ComponentModel.DataAnnotations;

namespace cmcs.Models
{
    public class ClaimModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Lecturer name is required.")]
        public string LecturerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Module name is required.")]
        public string ModuleName { get; set; } = string.Empty;

        [Range(1, 200, ErrorMessage = "Hours worked must be between 1 and 200.")]
        public double HoursWorked { get; set; }

        [Range(50, 1000, ErrorMessage = "Hourly rate must be between 50 and 1000.")]
        public double HourlyRate { get; set; }

        public double TotalAmount { get; set; } // Auto-calculated

        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        public string? DocumentPath { get; set; } // Optional uploaded file path

        public string? Notes { get; set; } // Optional notes

        public string Month { get; set; } = string.Empty; // Optional month

        // Optional prototype flags for future UI enhancements
        public bool? HoursFlag { get; set; }
        public bool? RateFlag { get; set; }
        public bool? DocumentFlag { get; set; }
        public string? CoordinatorComment { get; set; }
        public string ManagerComment { get; internal set; }
    }
}
