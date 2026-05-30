using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverController : ControllerBase
    {
        private readonly IDriver _service;

        public DriverController(IDriver service)
        {
            _service = service;
        }

        // GET: api/Driver/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var drivers = await _service.GetAllAsync();

            return Ok(ApiResponse<List<DriverDto>>.Ok(drivers, "Drivers retrieved successfully"));
        }

        // GET: api/Driver/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var driver = await _service.GetByIdAsync(id);

            if (driver == null)
                return NotFound(ApiResponse<DriverDto>.NotFound("Driver not found"));

            return Ok(ApiResponse<DriverDto>.Ok(driver, "Driver retrieved successfully"));
        }

        // POST: api/Driver
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DriverDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<DriverDto>.Fail("Driver data is required"));

            if (string.IsNullOrWhiteSpace(dto.DriverAname) ||
                string.IsNullOrWhiteSpace(dto.DriverEname))
            {
                return BadRequest(ApiResponse<DriverDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Driver names are required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            if (string.IsNullOrWhiteSpace(dto.Phone))
            {
                return BadRequest(ApiResponse<DriverDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Phone is required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<DriverDto>.Created(dto, "Driver created successfully"));
        }

        // PUT: api/Driver/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] DriverDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<DriverDto>.Fail("Driver data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<DriverDto>.NotFound("Driver not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<DriverDto>.Ok(dto, "Driver updated successfully"));
        }

        // DELETE: api/Driver/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<DriverDto>.NotFound("Driver not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Driver deleted successfully"));
        }

        // 🔥 BUSINESS: Set Online
        [HttpPatch("SetOnline/{id}")]
        public async Task<IActionResult> SetOnline(Guid id, bool isOnline)
        {
            var driver = await _service.GetByIdAsync(id);

            if (driver == null)
                return NotFound(ApiResponse<DriverDto>.NotFound("Driver not found"));

            driver.IsOnline = isOnline;

            await _service.UpdateAsync(driver);

            return Ok(ApiResponse<DriverDto>.Ok(driver, "Driver status updated"));
        }

        // 🔥 BUSINESS: Update Location
        [HttpPatch("UpdateLocation/{id}")]
        public async Task<IActionResult> UpdateLocation(Guid id, double lat, double lng)
        {
            var driver = await _service.GetByIdAsync(id);

            if (driver == null)
                return NotFound(ApiResponse<DriverDto>.NotFound("Driver not found"));

            driver.CurrentLatitude = lat;
            driver.CurrentLongitude = lng;
            driver.LastLocationUpdate = DateTime.UtcNow;

            await _service.UpdateAsync(driver);

            return Ok(ApiResponse<DriverDto>.Ok(driver, "Location updated successfully"));
        }

        // 🔥 BUSINESS: Set Busy
        [HttpPatch("SetBusy/{id}")]
        public async Task<IActionResult> SetBusy(Guid id, bool isBusy)
        {
            var driver = await _service.GetByIdAsync(id);

            if (driver == null)
                return NotFound(ApiResponse<DriverDto>.NotFound("Driver not found"));

            driver.IsBusy = isBusy;

            await _service.UpdateAsync(driver);

            return Ok(ApiResponse<DriverDto>.Ok(driver, "Driver busy status updated"));
        }
    }
}