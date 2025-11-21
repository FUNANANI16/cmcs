// Models/Claim.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace cmcs.Models
{
    public class Claim
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Month is required.")]
        public string Month { get; set; }

        [Required(ErrorMessage = "Hours Worked is required.")]
        [Range(0, 1000, ErrorMessage = "Hours must be a positive number.")]
        public int HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly Rate is required.")]
        [Range(0, 10000, ErrorMessage = "Hourly rate must be positive.")]
        public decimal HourlyRate { get; set; }

        [DataType(DataType.Currency)]
        public decimal TotalAmount { get; set; }

        public string Notes { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public string CoordinatorComment { get; set; } // Optional, for display
        public string ManagerComment { get; set; }     // Optional, filled during final approval

    }
}
