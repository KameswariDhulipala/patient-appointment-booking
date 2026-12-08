
using Microsoft.AspNetCore.Mvc;
using PatientAppointmentBooking.Services;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/appointment-slots")]
    public class AppointmentSlotsController : ControllerBase
    {
        private readonly AppointmentSlotService _slotService;

        public AppointmentSlotsController(AppointmentSlotService slotService)
        {
            _slotService = slotService;
        }

        [HttpGet("doctor/{doctorId}/available")]
        public async Task<IActionResult> GetAvailableSlots(
            int doctorId,
            [FromQuery] DateTime date)
        {
            if (doctorId <= 0)
            {
                return BadRequest("Invalid doctor ID.");
            }

            try
            {
                await _slotService.GenerateSlotsForDateAsync(
                    doctorId, date);

                var slots = await _slotService.GetAvailableSlotsByDoctorAsync(
                    doctorId, date);

                return Ok(slots);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Error loading appointment slots.",
                    error = ex.Message
                });
            }
        }
    }
}
