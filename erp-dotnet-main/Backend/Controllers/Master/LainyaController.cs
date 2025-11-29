using backend.Models;
using backend.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Controllers.Master
{
    [ApiController]
    [Route("api/lainya")]
    [Authorize]
    public class LainyaController : ControllerBase
    {
        private readonly LainyaRepository _masterLainyaRepository;

        public LainyaController(LainyaRepository masterLainyaRepository)
        {
            _masterLainyaRepository = masterLainyaRepository;
        }

        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Lainya>>> GetAll()
        {
            var lainya = await _masterLainyaRepository.GetAllAsync();
            return Ok(lainya);
        }

        [HttpGet("by-kode/{kode}")]
        public async Task<IActionResult> GetByKode(string kode)
        {
            try
            {
                var result = await _masterLainyaRepository.GetByKodeAsync(kode);
                if (result == null)
                    return NotFound($"Data with kode '{kode}' not found.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet("by-jenis/{jenis}")]
        public async Task<IActionResult> GetByJenis(string jenis)
        {
            try
            {
                var result = await _masterLainyaRepository.GetByJenisAsync(jenis);
                if (result == null)
                    return NotFound($"Data with jenis '{jenis}' not found.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
}
}
