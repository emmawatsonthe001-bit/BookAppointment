using System.Threading.Tasks;
using BookAppointment.Models;

namespace BookAppointment.Services
{
    // Placeholder AI service. Replace implementation to call OpenAI/Azure/etc.
    public class OpenAIService : IAIService
    {
        public Task<string> SuggestAppointmentNoteAsync(Appointment appointment)
        {
            var note = $"Suggested note: Patient {appointment.PatientName} for {appointment.Department} on {appointment.Start:yyyy-MM-dd HH:mm}.";
            return Task.FromResult(note);
        }
    }
}
