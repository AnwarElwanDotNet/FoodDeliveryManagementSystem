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
    public class MenuItemOptionService : BaseService<TbMenuItemOption, MenuItemOptionDto>, IMenuItemOption
    {
        public MenuItemOptionService(ITableRepository<TbMenuItemOption> repo, IMapper mapper,IUserService userService) : base(repo, mapper, userService)
        {
        }
    }
}
