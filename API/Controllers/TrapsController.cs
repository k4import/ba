using Core.DTOs;
using Core.DTOs.Trap;
using Core.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using System.Net;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ApiExplorerSettings(GroupName = "General")]
    [Area("General")]
    public class TrapsController : ControllerBase
    {
        private readonly ITrapService _trapService;
        public TrapsController(ITrapService trapService)
        {
            _trapService = trapService;
        }


        [HttpPost("CreatTrap")]
        [AllowAnonymous]
        public async Task<ActionResult<GlobalResponse>> AddTrap(TrapCreateDto dto)
        {
            var result = await _trapService.AddTrap(dto);

            if (!result.IsSuccess)
                return BadRequest(result);
            return Ok(result);
        }
        [AllowAnonymous]
        [HttpGet("LoadConfigurations")]
        public async Task<ActionResult<GlobalResponse>> TrapConfigurations(string serialNumber)
        {
            var res = await _trapService.TrapConfigurations(serialNumber);
            if (res.IsSuccess)
            {
                if (res.StatusCode == HttpStatusCode.NotFound)
                    return NotFound(res);
            }
            return Ok(res);
        }
    }
}
