using System.Threading.Tasks;
using BookAppointment.Models;

namespace BookAppointment.Services
{
    public interface IAIService
    {
        Task<string> SuggestAppointmentNoteAsync(Appointment appointment);
    }
}
