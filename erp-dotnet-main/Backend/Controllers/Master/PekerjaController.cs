using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Repository.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ERPMono.Controllers.Master
{
    [ApiController]
    [Route("api/pekerja")]
    [Authorize]
    public class PekerjaController : ControllerBase
    {
        private readonly PekerjaRepository _masterPekerjaRepository;

        public PekerjaController(PekerjaRepository masterWorkerRepository)
        {
            _masterPekerjaRepository = masterWorkerRepository;
        }

        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }
        [HttpPost("GetAll")]
    public async Task<IActionResult> GetAll([FromBody] PekerjaFilterRequest request)
    {
        try
        {
            // Memanggil service untuk mendapatkan data
            var result = await _masterPekerjaRepository.GetAllAsync(
                request.PageNumber,
                request.SearchTerm,
                request.Cabang,
                request.Status,
                request.PageSize
            );

            // Mengembalikan hasil dalam format JSON
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Menangani error dan mengembalikan pesan error
            return StatusCode(500, new { Message = ex.Message });
        }
    }
        [HttpGet("{id}")]
        public async Task<ActionResult<Pekerja>> GetWorkerById(int id)
        {
            var worker = await _masterPekerjaRepository.GetByIdAsync(id);
            if (worker == null)
            {
                return NotFound(new { message = "Data tidak ditemukan" });
            }

            return Ok(worker);
        }

        [HttpPost]
        public async Task<ActionResult<Pekerja>> CreateWorker(CreatePekerjaDto pekerjaDto)
        {
                string username=User.Claims.Where(X2=>X2.Type==ClaimTypes.Name).FirstOrDefault().ToString();  
            var workerId = await _masterPekerjaRepository.CreateAsync(pekerjaDto,username);
            var worker = await _masterPekerjaRepository.GetByIdAsync(workerId);

            // string username=User.Claims.Where(X2=>X2.Type==ClaimTypes.Name).FirstOrDefault().ToString();  

            return CreatedAtAction(nameof(GetWorkerById), new { id = worker.id }, worker);
                // var newId = await _repository.CreateOrderAsync(data, username);//menambahkan username 

            
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] UpdatePekerjaDto pekerjaDto)
        {
            string username=User.Claims.Where(X2=>X2.Type==ClaimTypes.Name).FirstOrDefault().ToString();  
            var existingWorker = await _masterPekerjaRepository.GetByIdAsync(id);
            if (existingWorker == null)
            {
                return NotFound(new { message = "Data tidak ditemukan" });
            }

            var updated = await _masterPekerjaRepository.UpdateAsync(id, pekerjaDto, username);
            if (updated == null)
            {
                return StatusCode(500, "A problem happened while handling your request.");
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorker(int id)
        {
            var worker = await _masterPekerjaRepository.GetByIdAsync(id);
            if (worker == null)
            {
                return NotFound(new { message = "Data tidak ditemukan" });
            }

            await _masterPekerjaRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
