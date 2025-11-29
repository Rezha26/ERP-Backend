using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ERPMono.Model;
using ERPMono.Repository;
using ERPMono.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using ERPMono.Model.Stock;


namespace ERPMono.Controllers
{
    [ApiController]

    [Route("api/mutation-stock")]
    // [Authorize]
    public class MutasiStcokController : ControllerBase
    {
        private readonly MutasiStockRepository _mutasiStockRepository;

        public MutasiStcokController(MutasiStockRepository mutasiStockRepository)
        {
            _mutasiStockRepository = mutasiStockRepository;
        }



        [HttpPost("getall")]
        public async Task<IActionResult> GetAllAsync([FromBody] FilterMutationStock filter)
        {
            try
            {
                var result = await _mutasiStockRepository.GetAllAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] TMutasiStockHCreate data)
        {
            try
            {
                // var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                // int idUser = Convert.ToInt32(userId);
                int idUser = 39;
                string result = await _mutasiStockRepository.CreateAsync(data, idUser);
                if (result == "Sukses")
                {
                    return Ok("successfuly Created");
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mutasiStockRepository.GetByIdAsync(id);
            if (result == null)
            {
                return NotFound("not found");
            }
            return Ok(result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Updatesync(int id, [FromBody] TMutasiStockHCreate data)
        {

            try
            {
                // var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                // int idUser = Convert.ToInt32(userId);
                int idUser = 39;
                string result = await _mutasiStockRepository.UpdateAsync(id, data, idUser);

                if (result == "Sukses")
                {
                    return Ok("successfully updated");
                }

                return BadRequest(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            try
            {
                // var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                // int idUser = Convert.ToInt32(userId);
                int idUser = 39;
                string result = await _mutasiStockRepository.DeleteAsync(id, idUser);

                if (result == "Sukses")
                {
                    return Ok("Successfuly deleted");
                }
                else
                {
                    return BadRequest(result);
                }
            }
            catch (Exception ex)
                {
                    return BadRequest(ex.Message);
                }
        }



        [HttpPut("unposting/{id}")]
        public async Task<IActionResult> ChangeUpnosting(int id, [FromBody] TMutasiStockHCreateRevisi data)
        {
            try
            {
                // var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
                // int idUser = Convert.ToInt32(userId);
                int idUser = 39;
                await _mutasiStockRepository.SetStatusUnpostingAsync(id,data,idUser);
                return Ok("Updated Succesfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // [HttpPut("approved/{id}")]
        // public async Task<IActionResult> ChangeApprove(int id)
        // {
        //     try
        //     {
        //         var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        //         int idUser = Convert.ToInt32(userId);
        //         await _mutasiStockRepository.SetStatusApproveAsync(id,idUser);
        //         return Ok("Updated Succesfully");
        //     }
        //     catch (Exception ex)
        //     {
        //         return BadRequest(ex.Message);
        //     }
        // }

        // [HttpPut("{id}/unapproved")]
        // public async Task<IActionResult> ChangeUnApprove (int id)
        // {
        //     try
        //     {
        //         var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        //         int idUser = Convert.ToInt32(userId);
        //         await _mutasiStockRepository.SetStatusUnapproveAsync(id,idUser);
        //         return Ok("Updated Succesfully");
        //     }
        //     catch (Exception ex)
        //     {
        //         return BadRequest(ex.Message);
        //     }
        // }

        // [HttpPut("{id}/revisi")]
        // public async Task<IActionResult> ChangeRevisi (int id , [FromBody] TMutasiStockHCreateRevisi data)
        // {
        //     try
        //     {
        //         var userId = User.Claims.FirstOrDefault(c => c.Type == "id")?.Value;
        //         int idUser = Convert.ToInt32(userId);
        //         await _mutasiStockRepository.SetStatusRevisiAsync(id,data,idUser);
        //         return Ok("Updated Succesfully");
        //     }
        //     catch (Exception ex)
        //     {
        //         return BadRequest(ex.Message);
        //     }
        // }

    }
}
