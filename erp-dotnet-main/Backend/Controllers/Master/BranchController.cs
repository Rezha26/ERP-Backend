using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model.Master;
using ERPMono.Repository.Master;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ERPMono.Controllers.Master
{
    [Route("api/branch")]
    [ApiController]
    // [Authorize]
    public class BranchController : ControllerBase
    {
        private readonly BranchRepository _masterBranchRepository;

        public BranchController(BranchRepository masterBranchRepository)
        {
            _masterBranchRepository = masterBranchRepository;
        }

        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Branch>>> GetAll()
        {
            var branch = await _masterBranchRepository.GetAllAsync();
            return Ok(branch);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Branch>> GetBranchById(int id)
        {
            var branch = await _masterBranchRepository.GetByIdAsync(id);
            if (branch == null)
            {
                return NotFound(new { message = "Data tidak ditemukan" });
            }
            return Ok(branch);
        }

        [HttpPost]
        public async Task<ActionResult<int>> CreateBranch([FromBody] CreateBranchDto data)
        {
            try
            {
                if (data == null)
                    return BadRequest(new { message = "Invalid data" });

                var newId = await _masterBranchRepository.CreateAsync(data);
                return CreatedAtAction(nameof(GetBranchById), new { id = newId }, new { message = "Purchase order created successfully", id = newId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating purchase order", error = ex.Message });
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateBranch(int id, [FromBody] UpdateBranchDto data)
        {
            try
            {
                if (data == null)
                    return BadRequest(new { message = "Invalid data" });

                var result = await _masterBranchRepository.UpdateAsync(id, data);
                if (result == 0)
                    return NotFound(new { message = "Purchase order not found" });

                return Ok(new { message = "Master Branch updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating purchase order", error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var existingBranch = await _masterBranchRepository.GetByIdAsync(id);
            if (existingBranch == null)
            {
                return NotFound(new { message = "Data tidak ditemukan" });
            }

            await _masterBranchRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}
