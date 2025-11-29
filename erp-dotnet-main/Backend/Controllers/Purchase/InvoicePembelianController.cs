using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Purchase;
using ERPMono.Repository.Purchase;

namespace ERPMono.Controllers.Purchase
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoicePembelianController : ControllerBase
    {
        private readonly InvoicePembelianRepository _repository;

        public InvoicePembelianController()
        {
            _repository = new InvoicePembelianRepository();
        }

        [HttpPost("Filter")]
        public async Task<IActionResult> PostFiltered([FromBody] InvoicePembelianFilterDto filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var result = await _repository.GetFilteredAsync(filter, pageNumber, pageSize);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        // GET: api/InvoicePembelian
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var invoices = await _repository.GetAllAsync(pageNumber, pageSize);
                return Ok(invoices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to access invoices.", Details = ex.Message });
            }
        }

        // GET: api/InvoicePembelian/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var invoice = await _repository.GetByIdAsync(id);
                if (invoice == null)
                    return NotFound(new { Message = "Invoice not found." });

                return Ok(invoice);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to access invoice.", Details = ex.Message });
            }
        }

        // POST: api/InvoicePembelian
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InvoicePembelianDTO data)
        {
            if (data == null)
                return BadRequest(new { Message = "Invalid invoice data." });

            try
            {
                var result = await _repository.CreateAsync(data);
                return Ok(new { Message = "Created successfully." });
            }
            catch (Exception ex)
            {
                // return StatusCode(500, new { Message = "Failed to create invoice.", Details = ex.Message });
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        // PUT: api/InvoicePembelian/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InvoicePembelianDTO data)
        {
            if (data == null || id <= 0)
                return BadRequest(new { Message = "Invalid invoice data or ID mismatch." });

            try
            {
                var result = await _repository.UpdateAsync(id, data);
                if (result == 0)
                    return NotFound(new { Message = "Invoice not found." });

                return Ok(new { Message = "Updated successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to update invoice.", Details = ex.Message });
            }
        }

        // DELETE: api/InvoicePembelian/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (result == 0)
                    return NotFound(new { Message = "Invoice not found." });

                return Ok(new { Message = "Deleted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to delete invoice.", Details = ex.Message });
            }
        }
    }
}