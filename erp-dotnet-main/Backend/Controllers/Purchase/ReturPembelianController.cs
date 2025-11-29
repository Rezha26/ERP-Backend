using Microsoft.AspNetCore.Mvc;
using ERPMono.Model.Purchase;
using ERPMono.Repository.Purchase;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

namespace ERPMono.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReturPembelianController : ControllerBase
    {
        private readonly ReturPembelianRepository _repository;

        public ReturPembelianController()
        {
            _repository = new ReturPembelianRepository();
        }

        // GET: api/ReturPembelian
        [HttpPost("GetAll")]
        public async Task<IActionResult> GetAll([FromBody] ReturPembelianFilterRequest request)
        {
            try
            {
                // Memanggil service untuk mendapatkan data
                var result = await _repository.GetAllReturAsync(
                    request.SearchTerm,
                    request.Tanggal,
                    request.CabangId,
                    request.SupplierId,
                    request.PageNumber,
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

        // GET: api/ReturPembelian/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ReturPembelian>> GetById(int id)
        {
            try
            {
                var data = await _repository.GetReturByIdAsync(id);
                if (data == null)
                    return NotFound("Retur Pembelian not found");

                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/ReturPembelian
        [HttpPost]
        public async Task<ActionResult<int>> Create([FromBody] CreateReturPembelian request)
        {
            // if (!ModelState.IsValid)
            //     return BadRequest("retur pembelian created successfully");
            try
            {
                var newId = await _repository.CreateReturAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = newId }, newId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT: api/ReturPembelian/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] CreateReturPembelian request)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data.");

            try
            {
                var result = await _repository.UpdateReturAsync(id, request);
                if (result == 0)
                    return NotFound("Retur Pembelian not found.");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/ReturPembelian/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteReturAsync(id);
                if (result == 0)
                    return NotFound("Retur Pembelian not found.");

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
