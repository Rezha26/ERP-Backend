using ERPMono.Model.Stock;
using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace ERPMono.Controllers
{
    [Route("api/stock-opname")]
    [Authorize]
    [ApiController]
    public class StockOpnameController : ControllerBase
    {
        private readonly OpnameStockRepository _opnameStockRepository;

        public StockOpnameController()
        {
            _opnameStockRepository = new OpnameStockRepository();
        }

        [HttpPost("getall")]
        public async Task<IActionResult> GetAllAsync([FromBody] GetAllStockOpnameRequest request)
        {
            try
            {
                // Mengambil data dari service menggunakan parameter yang diterima
                var result = await _opnameStockRepository.GetAllAsync(request.SearchTerm,request.Tanggal,request.GudangAsal,request.Cabang,request.JenisBarang,request.Status,request.PageNumber,request.PageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _opnameStockRepository.GetByIdAsync(id);
                if (result == null)
                {
                    return NotFound($"Data dengan ID {id} tidak ditemukan.");
                }
                return Ok(result);
            }
            catch
            {
                return StatusCode(500, "Terjadi kesalahan saat mengambil data.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TStockOpnameHCreate dto)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _opnameStockRepository.CreateStockOpnameAsync(dto,idUser);
                return Ok("Created Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("id")]
        public async Task<IActionResult> Update(int id, [FromBody] TStockOpnameHCreate dto)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _opnameStockRepository.UpdateStockOpnameAsync(id,dto,idUser);
                return Ok("Created Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("cancel/{id}")]
        public async Task<IActionResult> ChangeStatusCancel(int id)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _opnameStockRepository.SetStatusCancel(id,idUser);
                return Ok("Updated Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }




        // route for admin ppic
        [HttpPut("approved/{id}")]
        public async Task<IActionResult> ChangeStatusSelesai(int id)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _opnameStockRepository.SetStatusSelesai(id,idUser);
                return Ok("Updated Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("revisi/{id}")]
        public async Task<IActionResult> ChangeStatusRevisi(int id, TStockOpnameHCreateRevisi data)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _opnameStockRepository.SetStatusRevisi(id,idUser, data);
                return Ok("Updated Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);
                var result = await _opnameStockRepository.DeleteAsync(id, idUser);

                if (result)
                {
                    return Ok("Successfully deleted.");
                }
                return NotFound("data not found");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
