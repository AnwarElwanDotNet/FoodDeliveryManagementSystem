using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface IRating : IBaseService<TbRating, RatingDto>
    {
        Task<List<RatingListDto>> GetAllRating();
        Task<List<RatingDto>> GetByRestaurantIdAsync(Guid restaurantId);
        Task AddRatingWithCheckAsync(RatingDto dto, OrderStatus currentOrderStatus);
    }
}
