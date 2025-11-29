using ERPMono.Model;
using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using ERPMono.Services;
using Microsoft.AspNetCore.Authorization;

namespace ERPMono.Controllers
{
    [Route("api/suppliers")]
    [ApiController]
    [Authorize]
    public class SupplierController : ControllerBase
    {
        private readonly SupplierRepository _repositoryMsSupplierh;
        GeneralService general = new GeneralService();
        public SupplierController(SupplierRepository repositoryMsSupplierh)
        {
            _repositoryMsSupplierh = repositoryMsSupplierh;
        }

        [HttpGet("getall")]
        public ActionResult GetAll()
        {
            try
            {
                // Mendapatkan semua data kategori dari repository.
                var list = _repositoryMsSupplierh.GetAll();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("all/filter")]
        public async Task<ActionResult<IEnumerable<Supplierh>>> GetSupplierhs([FromBody] SupplierhRequest request)
        {
            try
            {
                var supplierhs = await _repositoryMsSupplierh.GetAllAsync(
                    request,
                    request.PageSize,
                    request.SearchTerm,
                    request.PageNumber
                    
                );

                return Ok(supplierhs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpGet("{id_supplier}")]
        public async Task<ActionResult<Supplierh>> GetSupplier(long id_supplier)
        {
            try
            {
                var supplierh = await _repositoryMsSupplierh.GetByIdAsync(id_supplier);
                if (supplierh == null)
                {
                    return NotFound(new { message = "Supplier not found." });
                }
                return Ok(supplierh);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplierAsync(CreateSupplierRequest createSupplierRequest)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                (int statusCode, string message) = await _repositoryMsSupplierh.AddSupplierAsync(createSupplierRequest, usr.id);
                return StatusCode(statusCode, message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An unexpected error occurred: {ex.Message}");
            }
        }

        [HttpPut("{id_supplierh}")]
        public async Task<IActionResult> UpdateSupplierAsync(long id_supplierh, [FromBody] CreateSupplierRequest updateSupplierRequest)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                var (statusCode, message) = await _repositoryMsSupplierh.UpdateSupplierAsync(id_supplierh, updateSupplierRequest, usr.id);

                // Kembalikan respon langsung sebagai string
                if (statusCode == 200)
                {
                    return Ok(message);
                }
                else
                {
                    return StatusCode(statusCode, message);
                }
            }
            catch (Exception ex)
            {
                // Menangani error yang tidak terduga
                return StatusCode(500, $"Terjadi kesalahan: {ex.Message}");
            }
        }


        [HttpDelete("{id_supplier}")]
        public async Task<ActionResult> DeleteSupplier(long id_supplier)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                var result = await _repositoryMsSupplierh.DeleteAsync(usr.id, id_supplier);
                return StatusCode(result.StatusCode, result.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", details = ex.Message });
            }
        }




    }
}
