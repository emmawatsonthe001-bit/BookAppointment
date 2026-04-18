using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BookAppointment.DTOs;
using BookAppointment.Models;
using BookAppointment.Repositories;
using Microsoft.Extensions.Logging;

namespace BookAppointment.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _repository;
        private readonly IAIService _aiService;
        private readonly ILogger<AppointmentService> _logger;

        public AppointmentService(
            IAppointmentRepository repository,
            IAIService aiService,
            ILogger<AppointmentService> logger)
        {
            _repository = repository;
            _aiService = aiService;
            _logger = logger;
        }

        public async Task<AppointmentDto?> GetAppointmentAsync(Guid id)
        {
            _logger.LogInformation("Getting appointment with ID: {AppointmentId}", id);
            var appointment = await _repository.GetByIdAsync(id);
            
            if (appointment == null)
            {
                _logger.LogWarning("Appointment not found with ID: {AppointmentId}", id);
                return null;
            }

            return MapToDto(appointment);
        }

        public async Task<(IEnumerable<AppointmentDto> Data, int Total)> GetAllAppointmentsAsync(int page = 1, int pageSize = 10)
        {
            _logger.LogInformation("Getting all appointments - Page: {Page}, PageSize: {PageSize}", page, pageSize);
            
            var appointments = await _repository.GetAllAsync(page, pageSize);
            var total = await _repository.GetTotalCountAsync();

            return (appointments.Select(MapToDto), total);
        }

        public async Task<(IEnumerable<AppointmentDto> Data, int Total)> GetAppointmentsByDepartmentAsync(string department, int page = 1, int pageSize = 10)
        {
            _logger.LogInformation("Getting appointments by department: {Department}", department);
            
            var appointments = await _repository.GetByDepartmentAsync(department, page, pageSize);
            var total = (await _repository.GetAllAsync(1, int.MaxValue))
                .Count(a => a.Department.ToLower() == department.ToLower());

            return (appointments.Select(MapToDto), total);
        }

        public async Task<(IEnumerable<AppointmentDto> Data, int Total)> GetAppointmentsByDateRangeAsync(DateTime start, DateTime end, int page = 1, int pageSize = 10)
        {
            _logger.LogInformation("Getting appointments between {Start} and {End}", start, end);
            
            var appointments = await _repository.GetByDateRangeAsync(start, end, page, pageSize);
            var total = (await _repository.GetAllAsync(1, int.MaxValue))
                .Count(a => a.Start >= start && a.Start <= end);

            return (appointments.Select(MapToDto), total);
        }

        public async Task<AppointmentDto> CreateAppointmentAsync(CreateAppointmentDto dto)
        {
            _logger.LogInformation("Creating appointment for patient: {PatientName}", dto.PatientName);

            var appointment = new Appointment
            {
                Id = Guid.NewGuid(),
                PatientName = dto.PatientName,
                Start = dto.Start,
                DurationMinutes = dto.DurationMinutes,
                Department = dto.Department,
                Status = "Confirmed",
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(appointment);
            await _repository.SaveChangesAsync();

            // Generate AI note asynchronously
            try
            {
                appointment.AiNote = await _aiService.SuggestAppointmentNoteAsync(appointment);
                await _repository.UpdateAsync(appointment);
                await _repository.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to generate AI note for appointment {AppointmentId}", appointment.Id);
            }

            _logger.LogInformation("Appointment created successfully with ID: {AppointmentId}", appointment.Id);
            return MapToDto(appointment);
        }

        public async Task<AppointmentDto> UpdateAppointmentAsync(Guid id, UpdateAppointmentDto dto)
        {
            _logger.LogInformation("Updating appointment with ID: {AppointmentId}", id);

            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null)
            {
                _logger.LogError("Appointment not found for update: {AppointmentId}", id);
                throw new KeyNotFoundException($"Appointment with ID {id} not found");
            }

            if (!string.IsNullOrEmpty(dto.PatientName))
                appointment.PatientName = dto.PatientName;
            if (dto.Start.HasValue)
                appointment.Start = dto.Start.Value;
            if (dto.DurationMinutes.HasValue)
                appointment.DurationMinutes = dto.DurationMinutes.Value;
            if (!string.IsNullOrEmpty(dto.Department))
                appointment.Department = dto.Department;
            if (!string.IsNullOrEmpty(dto.Status))
                appointment.Status = dto.Status;

            await _repository.UpdateAsync(appointment);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Appointment updated successfully: {AppointmentId}", appointment.Id);
            return MapToDto(appointment);
        }

        public async Task DeleteAppointmentAsync(Guid id)
        {
            _logger.LogInformation("Deleting appointment with ID: {AppointmentId}", id);

            var appointment = await _repository.GetByIdAsync(id);
            if (appointment == null)
            {
                _logger.LogError("Appointment not found for deletion: {AppointmentId}", id);
                throw new KeyNotFoundException($"Appointment with ID {id} not found");
            }

            await _repository.DeleteAsync(id);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Appointment deleted successfully: {AppointmentId}", id);
        }

        private static AppointmentDto MapToDto(Appointment appointment)
        {
            return new AppointmentDto
            {
                Id = appointment.Id,
                PatientName = appointment.PatientName,
                Start = appointment.Start,
                DurationMinutes = appointment.DurationMinutes,
                Department = appointment.Department,
                Status = appointment.Status,
                CreatedAt = appointment.CreatedAt,
                AiNote = appointment.AiNote
            };
        }
    }
}
