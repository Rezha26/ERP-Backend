using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;
using ERPMono.Model;
using Microsoft.AspNetCore.Authorization;
using ERPMono.Services;

namespace ERPMono.Controllers
{
    [Route("api/top")]
    [ApiController]
    [Authorize]

    public class TOPController : ControllerBase
    {
        GeneralService general = new GeneralService();
        private readonly TOPRepository _masterTOPRepository;

        public TOPController()
        {
            _masterTOPRepository = new TOPRepository(); // Inject MasterTOPRepository ke variabel yang sudah di declare
        }

        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        [HttpGet("getall")] // get all data
        public ActionResult GetAll()
        {
            try
            {
                // Mendapatkan semua data kategori dari repository.
                var list = _masterTOPRepository.GetAll();

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("getall/pagination")]
        [ProducesResponseType(typeof(PaginatedResult<MasterTOP>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll ([FromBody] Pagination request)

        {
            try
            {
                
                var list = await _masterTOPRepository.GetAllAsync(request.PageNumber, request.PageSize=10, request.searchTerm);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var top = await _masterTOPRepository.GetByIdAsync(id);

            if (top == null)
            {
                return NotFound();
            }

            return Ok(top);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMasterTOPDto masterTOP)
        {
            if (masterTOP == null)
            {
                return BadRequest("Invalid TOP data.");
            }

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int topId = await _masterTOPRepository.CreateAsync(usr.id, masterTOP);
                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateMasterTOPDto masterTOP)
        {
            var checkTOP = await _masterTOPRepository.GetByIdAsync(id);

            if (checkTOP == null)
            {
                return NotFound();
            }

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int updatedId = await _masterTOPRepository.UpdateAsync(id, usr.id, masterTOP);

                if (updatedId > 0)
                {
                    return Ok("Updated Successfully");
                }

                return NotFound("Updated Failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int deletedId = await _masterTOPRepository.DeleteAsync(usr.id, id);

                if (deletedId > 0)
                {
                    return Ok (new { message = "Deleted Successfully." });
                }

                return NotFound("Deleted Failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
