using ERPMono.Model;
using ERPMono.Repository;
using ERPMono.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Controllers
{
    [Route("api/items")]
    [ApiController]
    // [Authorize]
    public class BarangController : ControllerBase
    {
        private readonly ItemRepository _itemRepository;
        GeneralService general = new GeneralService();
        // Constructor with dependency injection
        public BarangController(
            ItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        [HttpGet("getall")] // get all data
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var list = await _itemRepository.GetAllAsync();

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpPost("all/filter")]
        public async Task<IActionResult> GetPaginated([FromBody] GetPaginatedRequest request)
        {
            // Validasi jenis barang
            var validJenisBarang = new List<string> { "Barang Baku", "Barang Setengah Jadi", "Barang Jadi" };
            if (!validJenisBarang.Contains(request.jenis_barang))
            {
                request.jenis_barang = string.Empty;
            }

            try
            {
                // Panggil repository untuk mendapatkan hasil
                var result = await _itemRepository.GetAllAsync(
                    request.PageNumber,
                    request.SearchTerm,
                    request.PageSize,
                    request.jenis_barang,
                    request.tipe_barang
                );
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<Item>> GetByIdAsync(int id)
        {
            var item = await _itemRepository.GetByIdAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateMsBarangRequest request)
        {

            try
            {
                if (ModelState.IsValid && request != null)
                {
                    var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                    var usr = general.GetUserByToken(user);
                    var result = await _itemRepository.CreateWithValidationAndTransactionAsync(usr.id, request);
                    return Ok("Created Successfully");
                }
                return BadRequest("Invalid data"); // Mengembalikan status 400 dengan pesan error
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // Mengembalikan status 400 dengan pesan error dari exception
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] CreateMsBarangRequest request)
        {

            if (request == null)
            {
                return BadRequest("Invalid barang data.");
            }

            try
            {
                var barang = await _itemRepository.GetByIdAsync(id);
                if (barang == null)
                {
                    return StatusCode(404, "item not found.");
                }
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                var success = await _itemRepository.UpdateAsync(usr.id, id, request);
                if (!success)
                {
                    return StatusCode(500, "Failed to update barang.");
                }

                return Ok("Updated Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }





        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                var result = await _itemRepository.DeleteAsync(usr.id, id);
                if (result > 0)
                {
                    return Ok("Item successfully deleted.");
                }
                return NotFound("Item not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
