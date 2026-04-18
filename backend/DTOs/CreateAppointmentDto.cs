using System;
using System.ComponentModel.DataAnnotations;

namespace BookAppointment.DTOs
{
    public class CreateAppointmentDto
    {
        [Required(ErrorMessage = "Patient name is required")]
        [StringLength(100, MinimumLength = 2, 
            ErrorMessage = "Patient name must be between 2 and 100 characters")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Start time is required")]
        public DateTime Start { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [Range(15, 480, ErrorMessage = "Duration must be between 15 and 480 minutes")]
        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Department must be between 2 and 50 characters")]
        public string Department { get; set; } = string.Empty;
    }

    public class UpdateAppointmentDto
    {
        [StringLength(100, MinimumLength = 2,
            ErrorMessage = "Patient name must be between 2 and 100 characters")]
        public string? PatientName { get; set; }

        public DateTime? Start { get; set; }

        [Range(15, 480, ErrorMessage = "Duration must be between 15 and 480 minutes")]
        public int? DurationMinutes { get; set; }

        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Department must be between 2 and 50 characters")]
        public string? Department { get; set; }

        [StringLength(50)]
        public string? Status { get; set; }
    }

    public class AppointmentDto
    {
        public Guid Id { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateTime Start { get; set; }
        public int DurationMinutes { get; set; }
        public string Department { get; set; } = string.Empty;
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? AiNote { get; set; }
    }
}
