using BL.Contract;
using BL.Dtos;
using Domain;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class OptionController : ControllerBase
    {
        private readonly IOption _service;

        public OptionController(IOption service)
        {
            _service = service;
        }

        // GET: api/Option/GetAll
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var options = await _service.GetAllAsync();

            return Ok(ApiResponse<List<OptionDto>>.Ok(options, "Options retrieved successfully"));
        }

        // GET: api/Option/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var option = await _service.GetByIdAsync(id);

            if (option == null)
                return NotFound(ApiResponse<OptionDto>.NotFound("Option not found"));

            return Ok(ApiResponse<OptionDto>.Ok(option, "Option retrieved successfully"));
        }

        // POST: api/Option
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OptionDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<OptionDto>.Fail("Option data is required"));

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(ApiResponse<OptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Name is required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            await _service.AddAsync(dto);

            return StatusCode(201,
                ApiResponse<OptionDto>.Created(dto, "Option created successfully"));
        }

        // PUT: api/Option/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] OptionDto dto)
        {
            if (dto == null)
                return BadRequest(ApiResponse<OptionDto>.Fail("Option data is required"));

            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<OptionDto>.NotFound("Option not found"));

            if (string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(ApiResponse<OptionDto>.Validation(
                    new List<ApiError>
                    {
                        new ApiError { Message = "Name is required", Code = "VALIDATION_ERROR" }
                    }
                ));
            }

            dto.Id = id;

            await _service.UpdateAsync(dto);

            return Ok(ApiResponse<OptionDto>.Ok(dto, "Option updated successfully"));
        }

        // DELETE: api/Option/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existing = await _service.GetByIdAsync(id);

            if (existing == null)
                return NotFound(ApiResponse<OptionDto>.NotFound("Option not found"));

            await _service.DeleteAsync(id);

            return Ok(ApiResponse<object>.Ok(null, "Option deleted successfully"));
        }
    }
}