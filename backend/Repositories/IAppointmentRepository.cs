using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookAppointment.Models;

namespace BookAppointment.Repositories
{
    public interface IAppointmentRepository
    {
        Task<Appointment?> GetByIdAsync(Guid id);
        Task<IEnumerable<Appointment>> GetAllAsync(int page = 1, int pageSize = 10);
        Task<int> GetTotalCountAsync();
        Task<IEnumerable<Appointment>> GetByDepartmentAsync(string department, int page = 1, int pageSize = 10);
        Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end, int page = 1, int pageSize = 10);
        Task AddAsync(Appointment appointment);
        Task UpdateAsync(Appointment appointment);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
