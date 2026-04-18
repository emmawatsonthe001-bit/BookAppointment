using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookAppointment.Data;
using BookAppointment.Models;
using Microsoft.EntityFrameworkCore;

namespace BookAppointment.Repositories
{
    public class AppointmentRepository : IAppointmentRepository
    {
        private readonly AppointmentDbContext _context;

        public AppointmentRepository(AppointmentDbContext context)
        {
            _context = context;
        }

        public async Task<Appointment?> GetByIdAsync(Guid id)
        {
            return await _context.Appointments.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Appointment>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Appointments
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _context.Appointments.CountAsync();
        }

        public async Task<IEnumerable<Appointment>> GetByDepartmentAsync(string department, int page = 1, int pageSize = 10)
        {
            return await _context.Appointments
                .Where(a => a.Department.ToLower() == department.ToLower())
                .OrderByDescending(a => a.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end, int page = 1, int pageSize = 10)
        {
            return await _context.Appointments
                .Where(a => a.Start >= start && a.Start <= end)
                .OrderBy(a => a.Start)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task AddAsync(Appointment appointment)
        {
            await _context.Appointments.AddAsync(appointment);
        }

        public Task UpdateAsync(Appointment appointment)
        {
            appointment.UpdatedAt = DateTime.UtcNow;
            _context.Appointments.Update(appointment);
            return Task.CompletedTask;
        }

        public async Task DeleteAsync(Guid id)
        {
            var appointment = await GetByIdAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
            }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
