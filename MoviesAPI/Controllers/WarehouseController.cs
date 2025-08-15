using Microsoft.AspNetCore.Mvc;
using MoviesAPI.Data;
using MoviesAPI.Services;
using System.Diagnostics;

namespace MoviesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WarehouseController : Controller
    {
        private readonly IWarehouseService _warehouseService;

        public WarehouseController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        [HttpGet]
        public async Task<IEnumerable<Warehouse>> GetAllWarehouses()
        {

            return await _warehouseService.GetAllWarehouses();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Warehouse>> GetWarehouseById(int id)
        {
            var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);

            if (warehouse == null)
            {
                return NotFound();
            }
            return Ok(warehouse);
        }

        [HttpPost]
        public async Task<ActionResult<Warehouse>> CreateWarehouse(Warehouse warehouse)
        {
            try
            {
                if (warehouse == null)
                {
                    return BadRequest("Warehouse cannot be null");
                }

                var createdWarehouse = await _warehouseService.CreateWarehouseAsync(warehouse);
                return Ok(createdWarehouse); // Temporarily return 200 OK
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWarehouse(int id, Warehouse warehouse)
        {
            if (id != warehouse.WarehouseId)
            {
                return BadRequest("Warehouse ID mismatch");
            }
            try
            {
                await _warehouseService.UpdateWarehouseAsync(id, warehouse);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWarehouse(int id)
        {
            var warehouse = await _warehouseService.GetWarehouseByIdAsync(id);
            if (warehouse == null)
            {
                return NotFound();
            }
            try
            {
                await _warehouseService.DeleteWarehouseAsync(warehouse);
            }
            catch (ArgumentNullException ex)
            {
                return BadRequest(ex.Message);
            }
            return NoContent();
        }


    }
}
