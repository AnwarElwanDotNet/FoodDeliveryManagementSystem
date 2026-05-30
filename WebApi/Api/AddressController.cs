using BL.Contract;
using BL.Dtos;
using Microsoft.AspNetCore.Mvc;
using WebApi.Models;

namespace WebApi.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AddressController : ControllerBase
    {
        private readonly IAddress _address;

        public AddressController(IAddress address)
        {
            _address = address;
        }

        // GET: api/Address/GetByUserId/{userId}
        [HttpGet("GetByUserId/{userId}")]
        public async Task<IActionResult> GetByUserId(Guid userId)
        {
            var addresses = await _address.GetAddressByUserId(userId);

            if (addresses == null || !addresses.Any())
            {
                return NotFound(
                    ApiResponse<List<AddressDto>>.NotFound("No addresses found for this user")
                );
            }

            return Ok(
                ApiResponse<List<AddressDto>>.Ok(addresses, "Addresses retrieved successfully")
            );
        }

        // GET: api/Address/GetById/{id}
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var address = await _address.GetByIdAsync(id);

            if (address == null)
            {
                return NotFound(
                    ApiResponse<AddressDto>.NotFound("Address not found")
                );
            }

            return Ok(
                ApiResponse<AddressDto>.Ok(address, "Address retrieved successfully")
            );
        }

        // POST: api/Address
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddressDto addressDto)
        {
            if (addressDto == null)
            {
                return BadRequest(
                    ApiResponse<AddressDto>.Fail("Address data is required")
                );
            }

            if (string.IsNullOrWhiteSpace(addressDto.FullEaddress))
            {
                return BadRequest(
                    ApiResponse<AddressDto>.Validation(
                        new List<ApiError>
                        {
                            new ApiError
                            {
                                Message = "FullEaddress is required",
                                Code = "VALIDATION_ERROR"
                            }
                        }
                    )
                );
            }

            // 🔥 IMPORTANT: AddAsync returns Task only (NO RETURN VALUE)
            await _address.AddAsync(addressDto);

            return StatusCode(201,
                ApiResponse<AddressDto>.Created(
                    addressDto,
                    "Address created successfully"
                )
            );
        }

        // PUT: api/Address/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] AddressDto addressDto)
        {
            if (addressDto == null)
            {
                return BadRequest(
                    ApiResponse<AddressDto>.Fail("Address data is required")
                );
            }

            var existingAddress = await _address.GetByIdAsync(id);

            if (existingAddress == null)
            {
                return NotFound(
                    ApiResponse<AddressDto>.NotFound("Address not found")
                );
            }

            if (string.IsNullOrWhiteSpace(addressDto.FullEaddress))
            {
                return BadRequest(
                    ApiResponse<AddressDto>.Validation(
                        new List<ApiError>
                        {
                            new ApiError
                            {
                                Message = "FullEaddress is required",
                                Code = "VALIDATION_ERROR"
                            }
                        }
                    )
                );
            }

            // 🔥 IMPORTANT: UpdateAsync returns Task only
            await _address.UpdateAsync(addressDto);

            return Ok(
                ApiResponse<AddressDto>.Ok(addressDto, "Address updated successfully")
            );
        }

        // DELETE: api/Address/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var existingAddress = await _address.GetByIdAsync(id);

            if (existingAddress == null)
            {
                return NotFound(
                    ApiResponse<AddressDto>.NotFound("Address not found")
                );
            }

            // 🔥 IMPORTANT: DeleteAsync returns Task only
            await _address.DeleteAsync(id);

            return Ok(
                ApiResponse<object>.Ok(null, "Address deleted successfully")
            );
        }
    }
}