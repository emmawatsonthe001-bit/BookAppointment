using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BookAppointment.DTOs;
using BookAppointment.Services;
using BookAppointment.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace BookAppointment.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _service;
        private readonly ILogger<AppointmentController> _logger;

        public AppointmentController(IAppointmentService service, ILogger<AppointmentController> logger)
        {
            _service = service;
            _logger = logger;
        }

        /// <summary>
        /// Get all appointments with pagination
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AppointmentDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<AppointmentDto>>>> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100; // Max 100 items per page

            var (data, total) = await _service.GetAllAppointmentsAsync(page, pageSize);
            var response = ApiResponse<IEnumerable<AppointmentDto>>.SuccessResponse(data, "Appointments retrieved successfully", total);
            
            _logger.LogInformation("Retrieved {Count} appointments (Page {Page}, Total {Total})", 
                ((IEnumerable<AppointmentDto>)response.Data!).Count(), page, total);
            
            return Ok(response);
        }

        /// <summary>
        /// Get appointment by ID
        /// </summary>
        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApiResponse<AppointmentDto>>> GetById(Guid id)
        {
            var appointment = await _service.GetAppointmentAsync(id);
            
            if (appointment == null)
            {
                _logger.LogWarning("Appointment not found: {AppointmentId}", id);
                return NotFound(ApiResponse<AppointmentDto>.ErrorResponse("Appointment not found"));
            }

            return Ok(ApiResponse<AppointmentDto>.SuccessResponse(appointment));
        }

        /// <summary>
        /// Get appointments by department
        /// </summary>
        [HttpGet("department/{department}")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AppointmentDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<AppointmentDto>>>> GetByDepartment(
            string department,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var (data, total) = await _service.GetAppointmentsByDepartmentAsync(department, page, pageSize);
            var response = ApiResponse<IEnumerable<AppointmentDto>>.SuccessResponse(
                data, 
                $"Appointments in {department} department retrieved successfully", 
                total);

            return Ok(response);
        }

        /// <summary>
        /// Get appointments by date range
        /// </summary>
        [HttpGet("date-range")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<AppointmentDto>>), 200)]
        public async Task<ActionResult<ApiResponse<IEnumerable<AppointmentDto>>>> GetByDateRange(
            [FromQuery] DateTime start,
            [FromQuery] DateTime end,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (start > end)
            {
                return BadRequest(ApiResponse<IEnumerable<AppointmentDto>>.ErrorResponse("Start date must be before end date"));
            }

            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var (data, total) = await _service.GetAppointmentsByDateRangeAsync(start, end, page, pageSize);
            var response = ApiResponse<IEnumerable<AppointmentDto>>.SuccessResponse(
                data,
                $"Appointments between {start:yyyy-MM-dd} and {end:yyyy-MM-dd} retrieved successfully",
                total);

            return Ok(response);
        }

        /// <summary>
        /// Create a new appointment
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), 201)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<AppointmentDto>>> Create([FromBody] CreateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<AppointmentDto>.ErrorResponse("Invalid appointment data"));
            }

            var appointment = await _service.CreateAppointmentAsync(dto);
            var response = ApiResponse<AppointmentDto>.SuccessResponse(appointment, "Appointment created successfully");

            _logger.LogInformation("Appointment created: {AppointmentId}", appointment.Id);

            return CreatedAtAction(nameof(GetById), new { id = appointment.Id }, response);
        }

        /// <summary>
        /// Update an existing appointment
        /// </summary>
        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<AppointmentDto>), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<ApiResponse<AppointmentDto>>> Update(
            Guid id,
            [FromBody] UpdateAppointmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ApiResponse<AppointmentDto>.ErrorResponse("Invalid update data"));
            }

            try
            {
                var appointment = await _service.UpdateAppointmentAsync(id, dto);
                var response = ApiResponse<AppointmentDto>.SuccessResponse(appointment, "Appointment updated successfully");

                _logger.LogInformation("Appointment updated: {AppointmentId}", id);

                return Ok(response);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse<AppointmentDto>.ErrorResponse("Appointment not found"));
            }
        }

        /// <summary>
        /// Delete an appointment
        /// </summary>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse), 200)]
        [ProducesResponseType(404)]
        public async Task<ActionResult<ApiResponse>> Delete(Guid id)
        {
            try
            {
                await _service.DeleteAppointmentAsync(id);
                var response = ApiResponse.SuccessResponse("Appointment deleted successfully");

                _logger.LogInformation("Appointment deleted: {AppointmentId}", id);

                return Ok(response);
            }
            catch (KeyNotFoundException)
            {
                return NotFound(ApiResponse.ErrorResponse("Appointment not found"));
            }
        }
    }
}
