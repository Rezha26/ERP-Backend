using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Model;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;

namespace ERPMono.Controllers
{
    [Route("api/finance")]
    [ApiController]
    public class FinanceController : ControllerBase
    {
        private readonly FinanceRepository _masterFinanceRepository;

        public FinanceController()
        {
            _masterFinanceRepository = new FinanceRepository(); // Inject MasterFinanceRepository ke variabel yang sudah di declare
        }

        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        [HttpPost("GET ALL")]
        [ProducesResponseType(typeof(PaginatedResult<MasterFinance>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllFinances([FromBody] Pagination request)
        {
            try
            {
                var list = await _masterFinanceRepository.GetAllAsync(request.PageNumber = 1, request.PageSize =10);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var finance = await _masterFinanceRepository.GetByIdAsync(id);

            if (finance == null)
            {
                return NotFound();
            }

            return Ok(finance);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMasterFinanceDTO masterFinance)
        {
            if (masterFinance == null)
            {
                return BadRequest("Invalid Finance data.");
            }

            if (!ModelState.IsValid)
            {
                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }

            // Cek apakah kd_keuangan sudah ada di database
            var existingFinance = await _masterFinanceRepository.GetByKdKeuanganAsync(masterFinance.kd_keuangan);
            if (existingFinance != null)
            {

                return BadRequest("Kode Keuangan sudah digunakan.");
            }

            try
            {
                int financeId = await _masterFinanceRepository.CreateAsync(masterFinance);
                var financeCreated = await _masterFinanceRepository.GetByIdAsync(financeId);

                // return CreatedAtAction(nameof(GetById), new { id = financeId }, financeCreated);
                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateMasterFinanceDTO masterFinance)
        {
            if (!ModelState.IsValid)
            {
                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }

            var checkFinance = await _masterFinanceRepository.GetByIdAsync(id);

            if (checkFinance == null)
            {
                return NotFound();
            }

            // Cek apakah kd_keuangan sudah ada di database
            var existingFinance = await _masterFinanceRepository.GetByKdKeuanganAsync(masterFinance.kd_keuangan);
            if (existingFinance != null && existingFinance.id != id)
            {

                return BadRequest("Kode Keuangan sudah digunakan.");
            }

            try
            {
                int updatedId = await _masterFinanceRepository.UpdateAsync(id, masterFinance);

                if (updatedId > 0)
                {
                    var updatedFinance = await _masterFinanceRepository.GetByIdAsync(updatedId);
                    return Ok("Updated Successfully");
                }

                return NotFound("Finance not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                int deletedId = await _masterFinanceRepository.DeleteAsync(id);

                if (deletedId > 0)
                {
                    return StatusCode(204, new { message = "Data has been successfully deleted." });
                }

                return NotFound("Finance not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
