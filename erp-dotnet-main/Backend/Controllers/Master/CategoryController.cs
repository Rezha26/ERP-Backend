using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Repository.Master;

namespace ERPMono.Controllers.Master
{
    [ApiController]
    [Route("api/category")]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryRepository _masterCategoryRepository; // Deklarasi variabel untuk repository kategori.

        public CategoryController()
        {
            // Menginisialisasi variabel repository dengan instance baru dari MasterCategoryRepository.
            _masterCategoryRepository = new CategoryRepository();
        }

        // Fungsi untuk memformat error dari ModelState dan mengembalikannya sebagai daftar string.
        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        [HttpGet] // get all data
        public ActionResult GetAll()
        {
            try
            {
                // Mendapatkan semua data kategori dari repository.
                var list = _masterCategoryRepository.GetAll();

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
            var category = await _masterCategoryRepository.GetByIdAsync(id);

            if (category == null)
            {
                return NotFound();
            }
            return Ok(category);
        }

        [HttpPost] //create data
        public async Task<IActionResult> Create([FromBody] CreateMasterCategoryDTO masterCategory)
        {
            if (masterCategory == null)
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
                int categoryId = await _masterCategoryRepository.CreateAsync(masterCategory);
                var categoryCreated = await _masterCategoryRepository.GetByIdAsync(categoryId);


                // return CreatedAtAction(nameof(GetById), new { id = categoryId }, categoryCreated);
                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {

                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")] //edit data
        public async Task<IActionResult> Update(int id, [FromBody] CreateMasterCategoryDTO masterCategory)
        {
            if (!ModelState.IsValid)
            {
                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }

            // Mengecek validitas id di database.
            var checkCategory = await _masterCategoryRepository.GetByIdAsync(id);

            if (checkCategory == null)
            {
                return NotFound();
            }

            try
            {
                // Memperbarui data 
                int updatedId = await _masterCategoryRepository.UpdateAsync(id, masterCategory);

                if (updatedId > 0)
                {
                    // Mendapatkan data kategori yang baru diperbarui berdasarkan ID.
                    var updatedCategory = await _masterCategoryRepository.GetByIdAsync(updatedId);

                    return Ok("Updated Successfully");
                }
                return NotFound("Category not found.");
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
                int deletedId = await _masterCategoryRepository.DeleteAsync(id);

                if (deletedId > 0)
                {
                    return StatusCode(204, new { message = "Data has been successfully deleted." });
                }
                return NotFound("Category not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }

}
