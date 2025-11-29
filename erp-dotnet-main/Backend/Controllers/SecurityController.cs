using ERPMono.Model;
using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;
using System.Linq;
using ERPMono.Services;

namespace ERPMono.Controllers
{
    [ApiController]
    [Route("api/security")]
    [Authorize]

    public class SecurityController : ControllerBase
    {
        GeneralService general = new GeneralService();
        private readonly SecurityRepository _securityRepository;

        public SecurityController()
        {
            _securityRepository = new SecurityRepository();
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboardAttributes()
        {
            try
            {
                var result = await _securityRepository.GetDashboardDataAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving dashboard data", details = ex.Message });
            }
        }

        [HttpPut("update")]
        public async Task<ActionResult> UpdateSecurityAkses([FromBody] UpdateAksesRequest data)
        {
            try
            {
                await _securityRepository.UpdateAksesAsync(data);
                return Ok("Security akses updated successfully");
            }
            catch
            {
                return StatusCode(500, "Error updating security akses");
            }
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetAksesByRole()
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;
                var usr = general.GetUserByToken(user);
                var aksesData = await _securityRepository.GetUserAksesByRole(usr.role);
                return Ok(aksesData);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Terjadi kesalahan saat mengambil data akses.", Error = ex.Message });
            }
        }


    }
}
