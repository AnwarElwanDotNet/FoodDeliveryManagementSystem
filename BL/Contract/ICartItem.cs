using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface ICartItem : IBaseService<TbCartItem,CartItemDto>
    {
    }
}
