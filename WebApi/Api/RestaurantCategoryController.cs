using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RestaurantCategoryController : ControllerBase
    {
        private readonly IRestaurantCategory _service;

        public RestaurantCategoryController(IRestaurantCategory service)
        {
            _service = service;
        }

        // 🔥 Link Category to Restaurant
        [HttpPost("Assign")]
        public async Task<IActionResult> Assign([FromBody] RestaurantCategoryDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RestaurantCategoryDto>.Fail("Data is required"));

            if (dto.RestaurantId == Guid.Empty || dto.CategoryId == Guid.Empty)
            {
                return BadRequest(ApiResponse<RestaurantCategoryDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError
                        {
                            Message = "RestaurantId and CategoryId are required",
                            Code = "VALIDATION_ERROR"
                        }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<RestaurantCategoryDto>.Created(dto, "Category assigned to restaurant"));
        }

        // 🔥 Remove relation
        [HttpDelete("Remove")]
        public async Task<IActionResult> Remove([FromBody] RestaurantCategoryDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<RestaurantCategoryDto>.Fail("Data is required"));

            // Note: normally you'd implement specific delete by composite keys in repo
            var all = await _service.GetAllAsync();

            var match = all.FirstOrDefault(x =>
                x.RestaurantId == dto.RestaurantId &&
                x.CategoryId == dto.CategoryId);

            if (match == null)
                return NotFound(ApiResponse<RestaurantCategoryDto>.NotFound("Relation not found"));

            await _service.DeleteAsync(match.Id);

            return Ok(ApiResponse<object>.Ok(null, "Relation removed successfully"));
        }

        // 🔥 Get all relations
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllAsync();

            return Ok(ApiResponse<List<RestaurantCategoryDto>>.Ok(
                data,
                "Relations retrieved successfully"
            ));
        }
    }
}