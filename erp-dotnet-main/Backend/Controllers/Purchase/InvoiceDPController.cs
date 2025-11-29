using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Purchase;
using ERPMono.Repository.Purchase;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;

namespace ERPMono.Controllers
{
    [ApiController]
    [Route("api/InvoiceDP")]
    public class InvoiceDPController : ControllerBase
    {
        private readonly InvoiceDPRepository _repository;

        public InvoiceDPController(InvoiceDPRepository repository)
        {
            _repository = repository;
        }

        [HttpPost("Filter")]
        [ProducesResponseType(typeof(PaginatedResult<InvoiceDP>), StatusCodes.Status200OK)]

        public async Task<IActionResult> PostFiltered([FromBody] InvoiceDPFilterDto filter, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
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


        // POST: api/invoiceDP
        [HttpPost]
        public async Task<IActionResult> CreateInvoiceDP([FromBody] InvoiceDPDTO invoiceDP)
        {
            try
            {
                if (invoiceDP == null)
                    return BadRequest("Invalid data.");

                int newId = await _repository.CreateAsync(invoiceDP);
                return Ok(new { Message = "Invoice DP created successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // GET: api/invoiceDP/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInvoiceDPById(int id)
        {
            var invoiceDP = await _repository.GetByIdAsync(id);
            if (invoiceDP == null)
            {
                return NotFound("Invoice DP not found.");
            }
            return Ok(invoiceDP);
        }

        // GET: api/invoiceDP
        [HttpGet]
        [ProducesResponseType(typeof(PaginatedResult<InvoiceDP>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetAllInvoiceDPs([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var invoices = await _repository.GetAllAsync(pageNumber, pageSize);
            return Ok(invoices);
        }

        // PUT: api/invoiceDP/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInvoiceDP(int id, [FromBody] InvoiceDPDTO invoiceDP)
        {
            try
            {
                if (invoiceDP == null || id <= 0)
                {
                    return BadRequest("Invalid data.");
                }

                var existingInvoice = await _repository.GetByIdAsync(id);
                if (existingInvoice == null)
                {
                    return NotFound("Invoice DP not found.");
                }

                await _repository.UpdateAsync(id, invoiceDP);
                return Ok(new { Message = "Invoice DP updated successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        // DELETE: api/invoiceDP/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvoiceDP(int id)
        {
            try
            {
                var invoiceDP = await _repository.GetByIdAsync(id);
                if (invoiceDP == null)
                {
                    return NotFound("Invoice DP not found.");
                }

                await _repository.DeleteAsync(id);
                return Ok(new { Message = "Invoice DP deleted successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }
    }
}
