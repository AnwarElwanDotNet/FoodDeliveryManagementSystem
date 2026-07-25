using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BL.Services
{
    public class RatingService : BaseService<TbRating, RatingDto>, IRating
    {
        private readonly IViewRepository<VwRating> _repo;
        private readonly IMapper _mapper;

        public RatingService(ITableRepository<TbRating> repo, IMapper mapper,
            IViewRepository<VwRating> viewRepository, IUserService userService)
            : base(repo, mapper, userService)
        {
            _repo = viewRepository;
            _mapper = mapper;
        }

        public async Task<List<RatingListDto>> GetAllRating()
        {
            var ratings = await _repo.GetAllAsync();
            return _mapper.Map<List<RatingListDto>>(ratings);
        }

        public async Task<List<RatingDto>> GetByRestaurantIdAsync(Guid restaurantId)
        {
            var ratings = await _repo.GetListAsync(x => x.RestaurantId == restaurantId);
            return _mapper.Map<List<RatingDto>>(ratings);
        }

        public async Task AddRatingWithCheckAsync(RatingDto dto, OrderStatus currentOrderStatus)
        {
            if (currentOrderStatus != OrderStatus.Delivered)
            {
                throw new Exception("You cannot rate an order that hasn't been delivered yet.");
            }

            await AddAsync(dto);
        }
    }
}