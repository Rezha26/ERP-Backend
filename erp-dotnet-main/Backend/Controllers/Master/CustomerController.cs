using ERPMono.Helpers;
using ERPMono.Model.Master;
using ERPMono.Repository;
using ERPMono.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPMono.Controllers
{
    [ApiController]
    [Route("api/customer")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerRepository _masterCustomerRepository;
        GeneralService general = new GeneralService();
        public CustomerController()
        {
            _masterCustomerRepository = new CustomerRepository(); // Inject MasterCustomerRepository ke variabel yang sudah dideklarasikan
        }

        // Helper method untuk memformat error dari ModelState
        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }


        [HttpGet("getall")]
        public ActionResult GetAll()
        {
            try
            {
                // Mendapatkan semua data kategori dari repository.
                var list = _masterCustomerRepository.GetAll();

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("getall/filter")] //get all data
        [ProducesResponseType(typeof(PaginatedResult<MasterCustomer>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll([FromBody] MsCustomerFilterDto request)
        {
            try
            {

                var list = await _masterCustomerRepository.GetAllAsync(request, request.PageNumber, request.PageSize = 10, request.searchTerm);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")] //get by id
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _masterCustomerRepository.GetByIdAsync(id);

            if (customer == null)
            {
                return NotFound();
            }

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMasterCustomerDTO masterCustomer)
        {
            if (masterCustomer == null)
            {
                return BadRequest("Invalid Customer data.");
            }

            if (!ModelState.IsValid)
            {
                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }

            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int customerId = await _masterCustomerRepository.CreateAsync(usr.id, masterCustomer);
                return Ok("Created Successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")] // edit data
        public async Task<IActionResult> Update(int id, [FromBody] CreateMasterCustomerDTO masterCustomer)
        {
            if (!ModelState.IsValid)
            {
                var errors = FormatModelStateErrors(ModelState);
                return BadRequest(new { Errors = errors });
            }
            var checkCustomer = await _masterCustomerRepository.GetByIdAsync(id);
            if (checkCustomer == null)
            {
                return NotFound();
            }
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int updatedId = await _masterCustomerRepository.UpdateAsync(id, usr.id, masterCustomer);

                if (updatedId > 0)
                {
                    return Ok("Updated Successfully");
                }

                return NotFound("Updated Failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")] // delete data 
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var user = User.Claims.Where(x => x.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name").FirstOrDefault()?.Value;//Mengambil emailAddress dari claim user yang sudah login
                var usr = general.GetUserByToken(user);
                int deletedId = await _masterCustomerRepository.DeleteAsync(usr.id, id);
                if (deletedId > 0)
                {
                    return Ok("Deleted Successfully"); 
                }
                return NotFound("Deleted Failed.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }
    }
}
