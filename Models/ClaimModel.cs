namespace cmcs.Models
{
    public class ClaimModel
    {
        public int Id { get; set; }
        public string LecturerName { get; set; }
        public string ModuleName { get; set; }
        public double HoursWorked { get; set; }
        public double HourlyRate { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public string DocumentPath { get; set; } // Path for uploaded file
        public string Notes { get; set; } // Optional notes from lecturer
    }
}

