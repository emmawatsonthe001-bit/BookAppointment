using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookAppointment.DTOs;

namespace BookAppointment.Services
{
    public interface IAppointmentService
    {
        Task<AppointmentDto?> GetAppointmentAsync(Guid id);
        Task<(IEnumerable<AppointmentDto> Data, int Total)> GetAllAppointmentsAsync(int page = 1, int pageSize = 10);
        Task<(IEnumerable<AppointmentDto> Data, int Total)> GetAppointmentsByDepartmentAsync(string department, int page = 1, int pageSize = 10);
        Task<(IEnumerable<AppointmentDto> Data, int Total)> GetAppointmentsByDateRangeAsync(DateTime start, DateTime end, int page = 1, int pageSize = 10);
        Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto);
        Task<AppointmentDto> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto);
        Task DeleteAppointmentAsync(Guid id);
    }
}
