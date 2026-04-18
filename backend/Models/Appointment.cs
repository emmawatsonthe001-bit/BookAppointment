using System;

namespace BookAppointment.Models
{
    public class Appointment
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string PatientName { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public int DurationMinutes { get; set; }
        public string Department { get; set; } = string.Empty;
        public string? Status { get; set; } = "Pending";
        public string? AiNote { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
