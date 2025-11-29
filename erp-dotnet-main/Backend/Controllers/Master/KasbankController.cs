using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Repository.Master;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;
using ERPMono.Model;

namespace ERPMono.Controllers.Master
{
    [ApiController]
    [Route("api/kasbank")]
    public class KasbankController : ControllerBase
    {
        private readonly KasbankRepository _masterKasbankRepository; // Deklarasi variabel untuk repository kategori.

        public KasbankController()
        {
            // Menginisialisasi variabel repository dengan instance baru dari MasterCategoryRepository.
            _masterKasbankRepository = new KasbankRepository();
        }

        // Fungsi untuk memformat error dari ModelState dan mengembalikannya sebagai daftar string.
        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        [HttpPost("GET ALL")] // get all data
        [ProducesResponseType(typeof(PaginatedResult<MasterKasbank>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllFinances([FromBody] Pagination request)
        {
            try
            {
                var list = await _masterKasbankRepository.GetAllAsync(request.PageNumber = 1, request.PageSize = 10);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("{id}")]//get by id.
        public async Task<IActionResult> GetById(int id)
        {
            // Mendapatkan data kategori berdasarkan ID yang diberikan.
            var category = await _masterKasbankRepository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpPost] //create data
        public async Task<IActionResult> Create([FromBody] CreateMasterKasbankDTO masterKasbank)
        {
            if (masterKasbank == null)
            {

                return BadRequest("Invalid Finance data.");
            }

            if (!ModelState.IsValid)
            {

                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }

            try
            {
                // Mendapatkan data kategori yang baru dibuat berdasarkan ID.
                int kasbankId = await _masterKasbankRepository.CreateAsync(masterKasbank);
                var kasbankCreated = await _masterKasbankRepository.GetByIdAsync(kasbankId);


                // return CreatedAtAction(nameof(GetById), new { id = kasbankId }, kasbankCreated);
                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")] //edit data
        public async Task<IActionResult> Update(int id, [FromBody] CreateMasterKasbankDTO masterKasbank)
        {
            if (!ModelState.IsValid)
            {
                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }

            // Mengecek validitas id di database.
            var checkKasbank = await _masterKasbankRepository.GetByIdAsync(id);

            if (checkKasbank == null)
            {
                return NotFound();
            }

            try
            {
                // Memperbarui data 
                int updatedId = await _masterKasbankRepository.UpdateAsync(id, masterKasbank);

                if (updatedId > 0)
                {
                    // Mendapatkan data kategori yang baru diperbarui berdasarkan ID.
                    var updatedKasbank = await _masterKasbankRepository.GetByIdAsync(updatedId);
                    return Ok("Updated Successfully");
                }
                return NotFound("Kasbank not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")] //delete data
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                // Menghapus kategori berdasarkan ID yang diberikan.
                int deletedId = await _masterKasbankRepository.DeleteAsync(id);

                if (deletedId > 0)
                {
                    return StatusCode(204, new { message = "Data has been successfully deleted." });
                }
                return NotFound("Kasbank not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}