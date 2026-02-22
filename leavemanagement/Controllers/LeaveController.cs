using Microsoft.AspNetCore.Mvc;
using leavemanagement.Models;
using leavemanagement.Services;

namespace leavemanagement.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;

        public LeaveController(ILeaveService leaveService)
        {
            _leaveService = leaveService;
        }

        // GET: api/Leave/history/1
        [HttpGet("history/{userId}")]
        public async Task<IActionResult> GetHistory(int userId)
        {
            var data = await _leaveService.GetLeaveHistoryAsync(userId);
            return Ok(data);
        }

        // GET: api/Leave/remaining/1
        [HttpGet("remaining/{userId}")]
        public async Task<IActionResult> GetRemaining(int userId)
        {
            var remaining = await _leaveService.GetRemainingLeaveAsync(userId);
            var currentMonth = await _leaveService.GetCurrentMonthAsync(userId);
            return Ok(new { remaining, currentMonth });
        }

        // POST: api/Leave/add
        [HttpPost("add")]
        public async Task<IActionResult> AddLeave([FromBody] LeaveRequest request)
        {
            try
            {
                var entry = await _leaveService.AddLeaveAsync(request);
                return Ok(entry);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}