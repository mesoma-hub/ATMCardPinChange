using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PinChange.Application.Interfaces;
using PinChange.Domain.Models;

namespace PinChange.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PinController : ControllerBase
    {
        private readonly IPinChangeService _pinChangeService;

        public PinController(IPinChangeService pinChangeService)
        {
            _pinChangeService = pinChangeService;
        }

        [HttpPost("change")]
        public async Task<ActionResult<PinChangeResponse>> ChangePin([FromBody] PinChangeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Pan) || string.IsNullOrWhiteSpace(request.NewPin))
                return BadRequest("PAN and PIN are required.");

            var result = await _pinChangeService.ChangePinAsync(request.Pan, request.NewPin);

            return Ok(new PinChangeResponse
            {
                Message = result
            });
        } 
    }
}
