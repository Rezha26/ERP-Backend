using ERPMono.Model;
using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using ERPMono.Services;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;

namespace ERPMono.Controllers
{
    [Route("api/brands")]//Attribut untuk mengambil nama controller sebagai nama route
    [ApiController]//Attribut yang menindikasikan bahwa semua tipe yang dipakai digunakan untuk melayani HTTP request
    [Authorize]
    public class BrandController : ControllerBase
    {
        private readonly BrandRepository BrandRepository;//Deklarasi variabel GeoTagRepository
        GeneralService general = new GeneralService();
        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }

        public BrandController()
        {
            BrandRepository = new BrandRepository();//Inject GeoTagRepository ke variabel yang sudah di declare
        }

        [HttpGet]
        public ActionResult GetAll()//Mengambil semua menu
        {
            try
            {
                var list = BrandRepository.GetAll();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost("getall/pagination")] //get all data
        [ProducesResponseType(typeof(PaginatedResult<Brand>), StatusCodes.Status200OK)]

        public async Task<IActionResult> GetAll([FromBody] Pagination request)
        {
            try
            {

                var list = await BrandRepository.GetAllAsync(request.PageNumber, request.PageSize = 10, request.searchTerm);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrandById(int id)
        {
            var brand = await BrandRepository.GetByIdAsync(id);

            if (brand == null)
            {
                return NotFound();
            }

            return Ok(brand);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBrand([FromBody] CreateBrandDto brand)
        {
            if (brand == null)
            {
                return BadRequest(new { message = "Invalid brand data." });
            }

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                // Call the repository to handle creation
                await BrandRepository.CreateAsync(usr.id, brand);

                // Return success message if the operation is successful
                return Ok(new { message = "Brand created successfully." });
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



        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateBrandDto brand)
        {

            var checkBrand = await BrandRepository.GetByIdAsync(id);

            if (checkBrand == null)
            {
                return NotFound();
            }

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int updatedId = await BrandRepository.UpdateAsync(usr.id, id, brand);

                if (updatedId > 0)
                {
                    var updatedBrand = await BrandRepository.GetByIdAsync(updatedId);
                    return Ok("Updated Successfully");
                }

                return NotFound("Brand not found.");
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
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int deletedId = await BrandRepository.DeleteAsync(usr.id, id);

                if (deletedId > 0)
                {
                    return Ok("Data has been successfully deleted.");
                }

                return NotFound("Brand not found.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }



    }
}
