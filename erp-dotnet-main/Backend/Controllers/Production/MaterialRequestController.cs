using static ERPMono.Model.Production.MaterialRequest;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using ERPMono.Model.Production;
using ERPMono.Repository.Production;
using ERPMono.Helpers;
using System.Threading.Tasks;
using Org.BouncyCastle.Asn1;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Linq;
using ERPMono.Repository.Master;
using System;
using ERPMono.Model;
using ERPMono.Repository;
using System.Security.Claims;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ERPMono.Controllers.Production
{
    [Route("api/mr")]
    [ApiController]
    //[Authorize]

    public class MaterialRequestController : ControllerBase
    {

        private readonly MaterialRequestRepository _mr;

        public MaterialRequestController(MaterialRequestRepository repository)
        {
            _mr = repository;
        }


        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
        }

        // GET: api/<MaterialRequestController>
        [HttpPost("all")]
        public async Task<IActionResult> Get(MRFilter_Dto filter)
        {
            try
            {
                return Ok(await _mr.GetAllMR_Async(filter));
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }

        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetMaterialById(int id)
        {
            try
            {
                var material = await _mr.GetById(id);

                if (material == null)
                {
                    return NotFound(new { message = "Material not found" });
                };
                return Ok(material);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        // POST api/<MaterialRequestController>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] MaterialReq_Dto data)
        {
            if (data == null)
            {
                return BadRequest(new { message = "Invalid Material Request data." });
            }

            try
            {
                string username = User.Claims.Where(x => x.Type == ClaimTypes.Name).FirstOrDefault().Value;
                // Call the repository to handle creation
                await _mr.CreateAsync(data, username);

                // Return success message if the operation is successful
                return Ok(new { message = "Material Request created successfully." });
            }
            catch (ArgumentException ex)
            {
                // Handle validation errors thrown by the repository
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Handle unexpected errors
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }

        // PUT api/<MaterialRequestController>/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] MaterialReq_Dto data)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = FormatModelStateErrors(ModelState);
                    return BadRequest(new { Errors = errors });

                }

                var checkMaterial = await _mr.GetById(id);
                if (checkMaterial == null)
                {
                    return NotFound(new { message = "Material not found" });
                };

                string username = User.Claims.Where(x => x.Type == ClaimTypes.Name).FirstOrDefault().Value;

                int updatedId = await _mr.UpdateMaterialRequest(id, data, username);

                if (updatedId > 0)
                {
                    return Ok("Updated Successfully");
                }

                return NotFound("Material Request record not found after update.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });

            }
        }

        // DELETE api/<MaterialRequestController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _mr.DeleteMaterialRequest(id);

                if (result > 0)
                    return Ok(new { message = "Material successfully deleted." });
                else
                    return NotFound(new { message = "Material not found." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}/print")]
        public async Task<IActionResult> GetMaterialPrint(int id)
        {
            try
            {
                var material = await _mr.GetPrint(id);

                if (material == null)
                {
                    return NotFound(new { message = "Material not found" });
                };
                return Ok(material);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet("{id}/cancel")]
        public IActionResult CancelMaterial(int id)
        {
            try
            {
                var cancel = _mr.Cancel(id);
                if (!cancel)
                {
                    return NotFound(new {message = "Material not found"});
                }
                return Ok("Material successfully canceled");
                
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
    }
}

