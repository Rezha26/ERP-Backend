using ERPMono.Model.Production;
using ERPMono.Repository;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace ERPMono.Controllers
{
    [Route("api/production-plans")]
    [ApiController]
    public class ProductionPlanController : ControllerBase
    {
        private readonly ProductionPlanRepository _productionPlanRepository;
        private readonly ProductionPlanDetailRepository _productionPlanItemRepository;

        public ProductionPlanController()
        {
            _productionPlanRepository = new ProductionPlanRepository();
            _productionPlanItemRepository = new ProductionPlanDetailRepository();
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductionPlan>>> GetProductionPlans(
            [FromQuery] string searchTerm = "",
            [FromQuery] DateTime? startDate = null,
            [FromQuery] string status = null,
            [FromQuery] int? cabangId = null,

            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10
        )
        {
            try
            {
                // Get production plans with filtering and pagination
                var result = await _productionPlanRepository.GetAllAsync(
                    searchTerm, startDate,status, cabangId, pageNumber, pageSize
                );

                // Check if there are any results
                if (result == null || result.Items == null || !result.Items.Any())
                {
                    return NotFound("No production plans found with the given filters.");
                }

                // Return the result with OK status
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var productionPlan = await _productionPlanRepository.GetByIdAsync(id);
                if (productionPlan == null)
                {
                    return NotFound($"Production plan with ID {id} not found.");
                }

                return Ok(productionPlan);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductionPlanRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                int requestBy = 1; // Replace with logic to get the user ID who made the request
                int newId = await _productionPlanRepository.CreateAsync(request.production_plan, requestBy);

                if (newId >= 0)
                {
                    foreach (var item in request.items)
                    {
                        await _productionPlanItemRepository.CreateAsync(newId, item);
                    }
                }

                return StatusCode(200, $"Success: {newId}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] ProductionPlanRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var affectedRows = await _productionPlanRepository.UpdateAsync(id, request.production_plan);

                if (affectedRows > 0)
                {
                    // Get all items for this production plan from the database
                    var existingItems = await _productionPlanItemRepository.GetByProductionPlanIdAsync(id);
                    var existingItemIds = existingItems.Select(i => i.id).ToHashSet();

                    var newItems = new List<CreateProductionPlanDetailItem>();
                    var updateItems = new List<CreateProductionPlanDetailItem>();

                    // Separate new and updated items
                    foreach (var item in request.items)
                    {
                        if (item.id == 0 || item.id == null)
                        {
                            newItems.Add(item); // New item
                        }
                        else if (item.id > 0)
                        {
                            updateItems.Add(item); // Updated item
                            existingItemIds.Remove(item.id.Value); // Remove from the list of existing item IDs
                        }
                    }

                    // Insert new items
                    if (newItems.Any())
                    {
                        foreach (var newItem in newItems)
                        {
                            await _productionPlanItemRepository.CreateAsync(id, newItem);
                        }
                    }

                    // Update existing items
                    if (updateItems.Any())
                    {
                        foreach (var updateItem in updateItems)
                        {
                            await _productionPlanItemRepository.UpdateAsync(updateItem.id.Value, updateItem);
                        }
                    }

                    // Delete items that are not included in the request but are in the database
                    if (existingItemIds.Any())
                    {
                        await _productionPlanItemRepository.DeleteItemsAsync(existingItemIds.ToList());
                    }

                    // Return updated production plan
                    var productionPlan = await _productionPlanRepository.GetByIdAsync(id);
                    if (productionPlan == null)
                    {
                        return NotFound($"Production plan with ID {id} not found.");
                    }

                    return Ok(new { message = "Successfully updated", data = productionPlan });
                }
                else
                {
                    return NotFound("Production plan not found.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var existingRequest = await _productionPlanRepository.GetByIdAsync(id);
                if (existingRequest == null)
                {
                    return NotFound($"Production plan with ID {id} not found.");
                }

                int deletedId = await _productionPlanRepository.DeleteAsync(id);
                return Ok(new { id = deletedId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        public class ProductionPlanRequestDto
        {
            public CreateProductionPlan production_plan { get; set; }
            public List<CreateProductionPlanDetailItem> items { get; set; }
        }
    }
}
