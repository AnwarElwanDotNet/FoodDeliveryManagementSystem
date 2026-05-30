using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemOptionController : ControllerBase
    {
        private readonly IMenuItemOption _service;

        public MenuItemOptionController(IMenuItemOption service)
        {
            _service = service;
        }

        // GET: api/MenuItemOption/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null)
                return NotFound(ApiResponse<MenuItemOptionDto>.NotFound("Option not found"));

            return Ok(ApiResponse<MenuItemOptionDto>.Ok(item, "Option retrieved successfully"));
        }

        // GET: api/MenuItemOption/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();

            return Ok(ApiResponse<List<MenuItemOptionDto>>.Ok(items, "Options retrieved successfully"));
        }

        // POST: api/MenuItemOption
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MenuItemOptionDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<MenuItemOptionDto>.Fail("Data is required"));

            if (dto.MenuItemId == Guid.Empty)
                return BadRequest(ApiResponse<MenuItemOptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "MenuItemId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (dto.OptionId == Guid.Empty)
                return BadRequest(ApiResponse<MenuItemOptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "OptionId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (dto.ExtraPrice < 0)
                return BadRequest(ApiResponse<MenuItemOptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "ExtraPrice cannot be negative", Code = "VALIDATION_ERROR" }
                    }
                ));

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<MenuItemOptionDto>.Created(dto, "Menu item option created successfully"));
        }

        // PUT: api/MenuItemOption/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] MenuItemOptionDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<MenuItemOptionDto>.Fail("Data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<MenuItemOptionDto>.NotFound("Option not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<MenuItemOptionDto>.Ok(dto, "Option updated successfully"));
        }

        // DELETE: api/MenuItemOption/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<MenuItemOptionDto>.NotFound("Option not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Option deleted successfully"));
        }
    }
}