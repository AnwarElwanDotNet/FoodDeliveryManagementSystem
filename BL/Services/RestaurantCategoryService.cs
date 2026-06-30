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
    public class RestaurantCategoryService : BaseService<TbRestaurantCategory, RestaurantCategoryDto>, IRestaurantCategory
    {
        public RestaurantCategoryService(ITableRepository<TbRestaurantCategory> repo, IMapper mapper, IUserService userService) : base(repo, mapper, userService)
        {
        }
    }
}
