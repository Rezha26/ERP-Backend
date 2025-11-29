using System;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Repository.Master;
using Microsoft.AspNetCore.Mvc;

namespace ERPMono.Controllers.Master
{
    [ApiController]
    [Route("api/[controller]")]
    public class WorkController : ControllerBase
    {
        private readonly WorkRepository _repository;

        public WorkController(WorkRepository repository)
        {
            _repository = repository;
        }

        // GET: api/MasterWork
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var works = await _repository.GetAllAsync();
                return Ok(works);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // GET: api/MasterWork/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var jenis_pekerjaan = await _repository.GetByIdAsync(id);
                if (jenis_pekerjaan == null)
                    return NotFound(new { message = "data tidak ditemukan" });

                return Ok(jenis_pekerjaan);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST: api/MasterWork
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkDto workDto)
        {
            try
            {
                if (workDto == null)
                    return BadRequest(new { message = "Invalid data" });

                int newId = await _repository.CreateAsync(workDto);
                return CreatedAtAction(nameof(GetById), new { id = newId }, new { id = newId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // PUT: api/MasterWork/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkDto workDto)
        {
            try
            {
                if (workDto == null)
                    return BadRequest(new { message = "Invalid data" });

                int updatedId = await _repository.UpdateAsync(id, workDto);
                if (updatedId == 0)
                    return NotFound(new { message = "Work not found" });

                return Ok(new { id = updatedId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // DELETE: api/MasterWork/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                bool isDeleted = await _repository.DeleteAsync(id);
                if (!isDeleted)
                    return NotFound(new { message = "Work not found" });

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}
