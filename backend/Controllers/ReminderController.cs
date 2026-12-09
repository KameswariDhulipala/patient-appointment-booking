
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using PatientAppointmentBooking.Services;

namespace PatientAppointmentBooking.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReminderController : ControllerBase
    {
        private readonly ReminderService _reminderService;

        public ReminderController(ReminderService reminderService)
        {
            _reminderService = reminderService;
        }

        [HttpPost("trigger")]
        public async Task<IActionResult> TriggerReminders()
        {
            try
            {
                var result =
                    await _reminderService.CheckAndSendReminders();

                return Ok(new
                {
                    message = "Reminder checking completed.",
                    checkedReminders = result.Checked,
                    smsSent = result.Sent,
                    smsFailed = result.Failed,
                    skipped = result.Skipped,
                    details = result.Details
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while checking reminders.",
                    error = ex.Message
                });
            }
        }
    }
}
