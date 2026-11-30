using CutiApp2.DTOs.LeaveRequest;
using CutiApp2.Enums;
using CutiApp2.Exceptions;
using CutiApp2.Models;
using CutiApp2.Services.Interfaces;

using Microsoft.AspNetCore.Mvc;

namespace CutiApp2.Controllers
{
    [ApiController]
    [Route("api/leave-requests")]
    //[Authorize]
    public class LeaveRequestsController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        ILogger<LeaveRequestsController> _logger;

        public LeaveRequestsController(ILeaveService leaveService, ILogger<LeaveRequestsController> logger)
        {
            this._leaveService = leaveService;
            this._logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateLeaveRequest([FromBody] LeaveRequestRequest request)
        {
            if (!long.TryParse(User.FindFirst("UserId")?.Value, out long userId))
            {
                return Unauthorized("User ID claim is missing or invalid.");
            }

            _logger.LogInformation(
                  "userId: {userId}",
                  User.Identity?.IsAuthenticated
              );


            LeaveRequestResponse? result =
                    await this._leaveService.CreateAsync(request, userId);

            return Created($"/api/leave-requests/{result!.Id}", result);

        }
        [HttpPut("{id:long}")]
        public async Task<IActionResult> UpdateStatusAsync(long id, [FromBody] EStatus newStatus)
        {
            LeaveRequestResponse? result = await this._leaveService.UpdateStatusAsync(id, newStatus);
            if (result == null)
            {
                NotFound(new { status = "error"});
                return null;
            }    
            
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<LeaveRequestResponse> responses = await this._leaveService.GetAllAsync();
            return Ok(responses);
        }

        [HttpGet("me")]
        public async Task<IActionResult> CreateLeaveRequest()
        {
            if (!long.TryParse(User.FindFirst("UserId")?.Value, out long userId))
            {
                return Unauthorized("User ID claim is missing or invalid.");
            }
            List<LeaveRequestResponse> result =
                    await this._leaveService.GetAllByUserId(userId);

            return Ok(result);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteLeaveRequest(long id)
        {
            try
            {
                if (!long.TryParse(User.FindFirst("UserId")?.Value, out long userId))
                {
                    return Unauthorized("User ID claim is missing or invalid.");
                }

                bool isDeleted = await this._leaveService.DeleteAsync(id, userId);

                return NoContent();
            }
            catch (NotFoundException) {

                throw;
            }

        }
    }
}
