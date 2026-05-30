using BL.Dtos;
using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Contract
{
    public interface ICart : IBaseService<TbCart,CartDto>
    {
        Task<List<CartSummaryView>> GetAllCarts();
    }
}
