using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ERPMono.Model;
using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;
using ERPMono.Services;
using System.Linq;
using RestSharp;

namespace ERPMono.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class GudangController : ControllerBase
    {
        private readonly GudangRepository _gudangRepository;
        GeneralService general = new GeneralService();
        public GudangController()
        {
            _gudangRepository = new GudangRepository();
        }

        [HttpGet("getall")] // get all data
        public ActionResult GetAll()
        {
            try
            {
                // Mendapatkan semua data kategori dari repository.
                var list = _gudangRepository.GetAll();

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("getall/pagination")]
        public async Task<ActionResult> GetAllfilter([FromBody] PaginatedSearchRequest request)
        {
            try
            {
                var result = await _gudangRepository.GetAllAsync( request.cabang, request.PageNumber, request.PageSize = 10, request.SearchTerm);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Return an error response if something goes wrong
                return BadRequest(new { message = $"Error: {ex.Message}" });
            }
        }


        // GET: api/gudang/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGudangById(int id)
        {
            try
            {
                var gudang = await _gudangRepository.GetByIdAsync(id);
                if (gudang == null)
                    return NotFound("Failed: Gudang not found.");
                return Ok(gudang);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to retrieve gudang data: {ex.Message}");
            }
        }

        // POST: api/gudang
        [HttpPost]
        public async Task<IActionResult> CreateGudang([FromBody] MsGudangCreate newGudang)
        {
            if (!ModelState.IsValid)
                return BadRequest("Failed: Invalid data.");

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                await _gudangRepository.CreateAsync(newGudang, usr.id); 
                return Ok("Success: Gudang created.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to create gudang: {ex.Message}");
            }
        }

        // PUT: api/gudang/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGudang(int id, [FromBody] MsGudangCreate updateGudang)
        {
            if (!ModelState.IsValid)
                return BadRequest("Failed: Invalid data.");

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                var affectedId = await _gudangRepository.UpdateAsync(id, updateGudang, usr.id);
                if (affectedId == 0)
                    return NotFound("Failed: Gudang not found or update failed.");

                return Ok("Success: Gudang updated.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to update gudang: {ex.Message}");
            }
        }

        // DELETE: api/gudang/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGudang(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                var affectedId = await _gudangRepository.DeleteAsync(id,usr.id);
                if (affectedId == 0)
                    return NotFound("Failed: Gudang not found or delete failed.");

                return Ok("Success: Gudang deleted.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete gudang: {ex.Message}");
            }
        }
    }
}
