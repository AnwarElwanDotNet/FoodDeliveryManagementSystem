using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemOptionController : ControllerBase
    {
        private readonly ICartItemOption _service;

        public CartItemOptionController(ICartItemOption service)
        {
            _service = service;
        }

        // GET: api/CartItemOption/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var item = await _service.GetByIdAsync(id);

            if (item == null)
                return NotFound(ApiResponse<CartItemOptionDto>.NotFound("Option not found"));

            return Ok(ApiResponse<CartItemOptionDto>.Ok(item, "Option retrieved successfully"));
        }

        // GET: api/CartItemOption/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var items = await _service.GetAllAsync();

            return Ok(ApiResponse<List<CartItemOptionDto>>.Ok(items, "Options retrieved successfully"));
        }

        // POST: api/CartItemOption
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CartItemOptionDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CartItemOptionDto>.Fail("Data is required"));

            if (dto.CartItemId == Guid.Empty)
                return BadRequest(ApiResponse<CartItemOptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "CartItemId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            if (dto.OptionId == Guid.Empty)
                return BadRequest(ApiResponse<CartItemOptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "OptionId is required", Code = "VALIDATION_ERROR" }
                    }
                ));

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<CartItemOptionDto>.Created(dto, "Option added to cart item successfully"));
        }

        // PUT: api/CartItemOption/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] CartItemOptionDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<CartItemOptionDto>.Fail("Data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CartItemOptionDto>.NotFound("Option not found"));

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<CartItemOptionDto>.Ok(dto, "Option updated successfully"));
        }

        // DELETE: api/CartItemOption/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<CartItemOptionDto>.NotFound("Option not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Option deleted successfully"));
        }
    }
}