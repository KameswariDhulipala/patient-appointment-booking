
using Microsoft.AspNetCore.Mvc;
using PatientAppointmentBooking.Services;
using PatientAppointmentBooking.Models;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkingHoursController : ControllerBase
    {
        private readonly WorkingHoursService _workingHoursService;

        public WorkingHoursController(WorkingHoursService workingHoursService)
        {
            _workingHoursService = workingHoursService;
        }

        // Get working hours for a doctor
        [HttpGet("{doctorId}")]
        public async Task<ActionResult<List<WorkingHours>>> GetWorkingHours(
            int doctorId)
        {
            var workingHours = await _workingHoursService
                .GetWorkingHoursByDoctorAsync(doctorId);

            // Return an empty array if no records exist
            return Ok(workingHours);
        }

        // Save or update one day's working hours
        [HttpPost]
        public async Task<ActionResult<WorkingHours>> SaveWorkingHours(
            [FromBody] WorkingHours workingHours)
        {
            if (workingHours == null || workingHours.DoctorId <= 0)
            {
                return BadRequest(new
                {
                    message = "Valid doctor ID is required."
                });
            }

            if (string.IsNullOrWhiteSpace(workingHours.DayOfWeek) ||
                string.IsNullOrWhiteSpace(workingHours.StartTime) ||
                string.IsNullOrWhiteSpace(workingHours.EndTime))
            {
                return BadRequest(new
                {
                    message = "Day, start time and end time are required."
                });
            }

            try
            {
                var result = await _workingHoursService
                    .SaveWorkingHoursAsync(workingHours);

                return Ok(new
                {
                    message = "Working hours saved successfully.",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Unable to save working hours.",
                    error = ex.Message
                });
            }
        }

        // Mark a day as closed
        [HttpPut("{doctorId}/{dayOfWeek}")]
        public async Task<IActionResult> MarkDayAsClosed(
            int doctorId,
            string dayOfWeek)
        {
            if (doctorId <= 0)
            {
                return BadRequest("Invalid doctor ID.");
            }

            var result = await _workingHoursService
                .MarkDayAsClosedAsync(doctorId, dayOfWeek);

            return Ok(new
            {
                message = "Day marked as closed.",
                data = result
            });
        }
    }
}
