using ERPMono.Model;
using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace ERPMono.Controllers
{
    [Route("api/purchase-request")]
    [ApiController]
    public class PurchaseRequestController : ControllerBase
    {
        private readonly PurchaseRequestRepository _purchaseRequestRepository;
        private readonly PurchaseRequestItemRepository _purchaseRequestItemRepository;

        public PurchaseRequestController()
        {
            _purchaseRequestRepository = new PurchaseRequestRepository();
            _purchaseRequestItemRepository = new PurchaseRequestItemRepository();
        }

        // GET: api/PurchaseRequest
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PurchaseRequest>>> GetPurchaseRequests(
            [FromQuery] string searchTerm = "",            // Parameter pencarian
            [FromQuery] int? cabangId = null,              // Filter cabang_id
            [FromQuery] string status = null,              // Filter status
            [FromQuery] DateTime? tanggal = null,          // Filter tanggal
            [FromQuery] int pageNumber = 1,                // Nomor halaman
            [FromQuery] int pageSize = 10                  // Ukuran halaman
        )
        {
            try
            {
                // Panggil service untuk mendapatkan data dengan pagination dan filter
                var result = await _purchaseRequestRepository.GetAllAsync(
                    searchTerm, cabangId, status, tanggal, pageNumber, pageSize
                );

                // Pastikan data berhasil ditemukan
                if (result == null || result.Items == null || !result.Items.Any())
                {
                    return NotFound("No purchase requests found with the given filters.");
                }

                // Kembalikan hasil dengan status OK
                return Ok(result);
            }
            catch (Exception ex)
            {
                // Tangani error dan kembalikan response dengan pesan error
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        // GET: api/PurchaseRequest/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var purchaseRequest = await _purchaseRequestRepository.GetByIdAsync(id);
                if (purchaseRequest == null)
                {
                    return NotFound($"Purchase request with ID {id} not found.");
                }

                return Ok(purchaseRequest);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] PurchaseRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int requestBy = 1;
                int newId = await _purchaseRequestRepository.CreateAsync(request.purchase_request, requestBy);
                if(newId >= 0){
                    foreach (var item in request.items)
                    {
                        await _purchaseRequestItemRepository.CreateAsync( newId, item);
                    }
                }
                return CreatedAtAction(nameof(GetById), new { id = newId }, new { id = newId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] PurchaseRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                // Update PurchaseRequest terlebih dahulu
                var affectedRows = await _purchaseRequestRepository.UpdateAsync(id, request.purchase_request);

                if (affectedRows > 0)
                {
                    // Ambil semua item yang sudah ada di database berdasarkan purchase_request_id
                    var existingItems = await _purchaseRequestItemRepository.GetByPurchaseRequestIdAsync(id);
                    var existingItemIds = existingItems.Select(i => i.id).ToHashSet();

                    var newItems = new List<PurchaseRequestItemCreate>();
                    var updateItems = new List<PurchaseRequestItemCreate>();

                    // Loop untuk memisahkan item baru dan item yang perlu di-update
                    foreach (var item in request.items)
                    {
                        if (item.id == 0 || item.id == null)
                        {
                            newItems.Add(item); // Tambah item baru
                        }
                        else if (item.id > 0)
                        {

                            updateItems.Add(item); // Update item yang sudah ada
                            existingItemIds.Remove(item.id.Value); // Hapus dari daftar existingItemIds yang sudah diproses
                        }
                    }

                    // Insert item baru
                    if (newItems.Any())
                    {
                        foreach (var newItem in newItems)
                        {
                            await _purchaseRequestItemRepository.CreateAsync(id, newItem);
                        }
                    }

                    // Update item yang sudah ada
                    if (updateItems.Any())
                    {
                        foreach (var updateItem in updateItems)
                        {
                            await _purchaseRequestItemRepository.UpdateAsync(updateItem.id.Value, updateItem);
                        }
                    }

                    // Hapus item yang tidak ada di request tapi ada di database
                    if (existingItemIds.Any())
                    {
                        await _purchaseRequestItemRepository.DeleteItemsAsync(existingItemIds.ToList());
                    }

                    // Mengembalikan status 204 No Content setelah sukses
                   var purchaseRequest = await _purchaseRequestRepository.GetByIdAsync(id);
                    if (purchaseRequest == null)
                    {
                        return NotFound($"Purchase request with ID {id} not found.");
                    }
                    return ApiResponseHelper.CreateSuccessResponse(purchaseRequest, "Successfully updated");
                }
                else
                {
                    return ApiResponseHelper.CreateNotFoundResponse("Purchase request not found.");

                }
            }
            catch (Exception ex)
            {
                return ApiResponseHelper.CreateErrorResponse($"Internal server error: {ex.Message}");
            }
        }





        // DELETE: api/PurchaseRequest/5



        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingRequest = await _purchaseRequestRepository.GetByIdAsync(id);
                if (existingRequest == null)
                {
                    return NotFound($"Purchase request with ID {id} not found.");
                }

                int deletedId = await _purchaseRequestRepository.DeleteAsync(id);
                return Ok(new { id = deletedId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [HttpGet("good-received")]
        public async Task<IActionResult> GetGoodReceivedItems()
        {
            var items = await _purchaseRequestRepository.GetPurchaseRequestWithItemsHavingQtyGrAsync();
            return Ok(items);
        }
        [HttpGet("purchase-order")]
        public async Task<IActionResult> GetPurchaseOrderItems()
        {
            var items = await _purchaseRequestRepository.GetPurchaseRequestWithItemsHavingQtyPOAsync();
            return Ok(items);
        }


        public class PurchaseRequestDto
        {
            public PurchaseRequestCreate purchase_request { get; set; }
            public List<PurchaseRequestItemCreate> items { get; set; }
        }
    }
}
