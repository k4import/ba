using Core.DTOs;
using Core.DTOs.Trap.TrapRead;
using Core.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "General")]
    [Area("General")]
    public class TrapReadController : ControllerBase
    {
        private readonly ITrapReadService _trapReadService;
        public TrapReadController(ITrapReadService trapReadService)
        {
            _trapReadService = trapReadService;
        }

        [HttpPost("CreateTrapReading")]
        [AllowAnonymous]
        public async Task<ActionResult<GlobalResponse>> CreateTrapReading(ReadDetailsCreateDto dto)
        {
            var res = await _trapReadService.CreateTrapReading(dto);
            if (!res.IsSuccess)
                return BadRequest(res);
            return Ok(res);
        }

    }
}
