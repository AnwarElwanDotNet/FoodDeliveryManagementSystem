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
    public class OrderItemService : BaseService<TbOrderItem, OrderItemDto>, IOrderItem
    {
        public OrderItemService(ITableRepository<TbOrderItem> repo, IMapper mapper,IUserService userService) : base(repo, mapper, userService)
        {
        }
    }
}
