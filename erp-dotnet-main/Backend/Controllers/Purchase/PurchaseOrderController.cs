
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERPMono.Model.Purchase;
using ERPMono.Repository.Purchase;
using Microsoft.AspNetCore.Authorization;
using Org.BouncyCastle.Math.EC.Rfc7748;
using System.Linq;
using System.Security.Claims;

namespace ERPMono.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PurchaseOrderController : ControllerBase
    {
        private readonly PurchaseOrderRepository _repository;

        public PurchaseOrderController()
        {
            _repository = new PurchaseOrderRepository();
        }

    [HttpPost("GetAll")]
    public async Task<IActionResult> GetAll([FromBody] PurchaseOrderFilterRequest request)
    {
        try
        {
            // Memanggil service untuk mendapatkan data
            var result = await _repository.GetAllOrderAsync(
                request.SearchTerm,
                request.Tanggal,
                request.Cabang,
                request.Supplier,
                request.Status,
                request.PageNumber,
                request.PageSize
            );

            // Mengembalikan hasil dalam format JSON
            return Ok(result);
        }
        catch (Exception ex)
        {
            // Menangani error dan mengembalikan pesan error
            return StatusCode(500, new { Message = ex.Message });
        }
    }

        // GET: api/PurchaseOrder/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var order = await _repository.GetOrderByIdAsync(id);
                if (order == null)
                    return NotFound(new { message = "Purchase order not found" });

                return Ok(order);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving purchase order by ID", error = ex.Message });
            }
        }

        // POST: api/PurchaseOrder
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] PurchaseOrderCreate data)
        {
            try
            {
                if (data == null)
                return BadRequest(new { message = "Invalid data" });
                string username=User.Claims.Where(X=>X.Type==ClaimTypes.Name).FirstOrDefault().ToString();  
                var newId = await _repository.CreateOrderAsync(data, username);

                return CreatedAtAction(nameof(GetById), new { id = newId }, new { message = "Purchase order created successfully", id = newId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating purchase order", error = ex.Message });
            }
        }

        // PUT: api/PurchaseOrder/{id}
        [HttpPut("update")]
        public async Task<IActionResult> Update(int id, [FromBody] PurchaseOrderCreate data)
        {
            try
            {
                if (data == null)
                    return BadRequest(new { message = "Invalid data" });
                string username=User.Claims.Where(X2=>X2.Type==ClaimTypes.Name).FirstOrDefault().ToString();  
                var result = await _repository.UpdateOrderAsync(id, data, username);
                if (result == 0)
                    return NotFound(new { message = "Purchase order not found" });

                return Ok(new { message = "Purchase order updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating purchase order", error = ex.Message });
            }
        }
        // DELETE: api/PurchaseOrder/{id}
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteOrderAsync(id);
                if (result == 0)
                    return NotFound(new { message = "Purchase order not found" });

                return Ok(new { message = "Purchase order deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting purchase order", error = ex.Message });
            }
        }
        [HttpPost("Save Draft")]
        public async Task<IActionResult> SaveDraft(int id)
        {
            if (id <= 0)
                return BadRequest(new { Message = "Invalid Purchase Order ID." });

            try
            {
                int result = await _repository.SaveDraftAsync(id);

                if (result > 0)
                {
                    return Ok(new { Message = $"Purchase Order with ID {id} successfully Save." });
                }

                return NotFound(new { Message = $"Purchase Order with ID {id} not found or already Save." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while Save the Purchase Order.", Details = ex.Message });
            }
        }
        [HttpPost("Submit")]
        public async Task<IActionResult> SubmitPurchaseOrder(int id)
        {
            if (id <= 0)
                return BadRequest(new { Message = "Invalid Purchase Order ID." });

            try
            {
                int result = await _repository.SubmitOrderAsync(id);

                if (result > 0)
                {
                    return Ok(new { Message = $"Purchase Order with ID {id} successfully submitted." });
                }

                return NotFound(new { Message = $"Purchase Order with ID {id} not found or already processed." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while submitting the Purchase Order.", Details = ex.Message });
            }
        }
        [HttpPost("cancel")]
        public async Task<IActionResult> CancelPurchaseOrder(int id)
        {
                    
                    try
                    {
                            if (id <= 0)
                        {
                            return BadRequest(new { Message = "Invalid Purchase Order ID." });
                        }

                        var result = await _repository.CancelOrderAsync(id);

                        if (result == 0)
                        {
                            return NotFound($"Purchase Order with ID {id} could not be found or is already cancel.");
                        }

                        return Ok(new { Message = "Purchase Order cancel successfully.", id = result });
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { Message = ex.Message });
                    }
                }
        [HttpPost("approve")]
                public async Task<IActionResult> ApproveOrder(int id)
                {
                    
                    try
                    {
                            if (id <= 0)
                        {
                            return BadRequest(new { Message = "Invalid Purchase Order ID." });
                        }

                        var result = await _repository.ApproveOrderAsync(id);
                        

                        if (result == 0)
                        {
                            return NotFound($"Purchase Order with ID {id} could not be found or is already approved.");
                        }

                        return Ok(new { Message = "Purchase Order approved successfully.", id = result });
                    }
                    catch (Exception ex)
                    {
                        return BadRequest(new { Message = ex.Message });
                    }
                }
[HttpPost("complete")]
    public async Task<IActionResult> CompleteOrderIfReady(int id)
        {
            try
            {
                var result = await _repository.CompleteOrderIfReadyAsync(id);

                if (result == 0)
                {
                    return BadRequest(new { success = false, message = "Purchase Order tidak dapat diselesaikan karena ada item yang belum selesai atau Good Received belum selesai." });
                }

                return Ok(new { success = true, message = $"Purchase Order dengan ID {id} berhasil diselesaikan." });
            }
            catch (Exception ex)
            {
                // Menangani kesalahan dan memberikan pesan error
                return StatusCode(500, new { success = false, message = $"Terjadi kesalahan: {ex.Message}" });
            }
        }
    


   [HttpPost("RejectOrder")]
public async Task<IActionResult> RejectOrder([FromBody] RejectOrderReason request)
{
    try
    {

        // Validasi input
        if (request == null || request.id <= 0 || string.IsNullOrEmpty(request.keretangan_reject))
        {
            return BadRequest(new
            {
                success = false,
                message = "Data tidak valid. Pastikan ID dan keterangan penolakan diisi."
            });
        }

            string username=User.Claims.Where(X2=>X2.Type==ClaimTypes.Name).FirstOrDefault().ToString();  
            var result = await _repository.RejectOrderAsync(request.id, request.keretangan_reject, username);
        return Ok(new
        {
            success = true,
            message = $"Purchase Order dengan ID {result} berhasil di-reject.",
            id = result
        });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new
        {
            success = false,
            message = $"Terjadi kesalahan: {ex.Message}"
        });
    }
}


            [HttpGet("print")]
        public async Task<IActionResult> PrintByIdAsync(int id)
        {
            try
            {
                var result = await _repository.PrintByIdAsync(id);

                if (result == null)
                {
                    return NotFound(new { message = $"Data Purchase Order dengan ID {id} tidak ditemukan." });
                }

                return Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                // Mengembalikan 404 jika data tidak ditemukan
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                // Menangani error lainnya
                return StatusCode(500, new { message = "Terjadi kesalahan saat memproses permintaan.", error = ex.Message });
            }
        }
        }
    }
