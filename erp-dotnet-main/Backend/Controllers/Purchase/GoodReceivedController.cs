using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model;
using ERPMono.Repository;
using Microsoft.AspNetCore.Authorization;


namespace ERPMono.Controllers
{
    [ApiController]

    [Route("api/GoodReceived")]
    [Authorize]
    public class GoodReceivedController : ControllerBase
    {
        private readonly GoodReceivedRepository _goodReceivedRepository;

        public GoodReceivedController(GoodReceivedRepository goodReceivedRepository)
        {
            _goodReceivedRepository = goodReceivedRepository;
        }

        private List<string> FormatModelStateErrors(ModelStateDictionary modelState)
        {
            return modelState.Values.SelectMany(v => v.Errors)
                                    .Select(e => e.ErrorMessage)
                                    .ToList();
        }



        [HttpPost("getall")]
        public async Task<IActionResult> GetAllAsync([FromBody] GRFilterDto filter)
        {
            try
            {
                var result = await _goodReceivedRepository.GetAllAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TGoodReceivedHCreateDTO dto)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _goodReceivedRepository.CreateAsync(dto,idUser);
                return Ok("Created Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _goodReceivedRepository.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound("not found");
            }
            return Ok(result);
        }
        [HttpGet("print/{id}")]
        public async Task<IActionResult> Print(int id)
        {
            var result = await _goodReceivedRepository.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound("not found");
            }
            return Ok(result);
        }


        [HttpPut("{id}")]
         public async Task<IActionResult> Update(int id,[FromBody] TGoodReceivedHCreateDTO dto)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _goodReceivedRepository.UpdateAsync(id,dto,idUser);
                return Ok("Updated Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("unposting/{id}")]
         public async Task<IActionResult> ChangeUpnosting(int id)
        {
            try
            {
                var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                int idUser = Convert.ToInt32(userId);

                await _goodReceivedRepository.SetStatusUnpostingAsync(id,idUser);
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
                var result = await _goodReceivedRepository.DeleteAsync(id, idUser);

                if (result)
                {
                    return Ok("GoodReceived and related items successfully deleted.");
                }
                return NotFound("GoodReceived data not found.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
