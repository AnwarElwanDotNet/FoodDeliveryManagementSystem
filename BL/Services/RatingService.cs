using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Services
{
    public class RatingService : BaseService<TbRating, RatingDto>, IRating
    {
        private readonly IViewRepository<VwRating> _repo;
        private readonly IMapper _mapper;
        public RatingService(ITableRepository<TbRating> repo, IMapper mapper,
            IViewRepository<VwRating> viewRepository,IUserService userService) : base(repo, mapper, userService)
        {
            _repo = viewRepository;
            _mapper = mapper;
        }

        public async Task<List<RatingListDto>> GetAllRating()
        {
            var rating = await _repo.GetAllAsync();
            return _mapper.Map<List<RatingListDto>>(rating);
        }
    }
}
