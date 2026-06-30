using BL.Dtos;
using Domain;

namespace BL.Contract
{
    public interface ICart : IBaseService<TbCart, CartDto>
    {
        Task<List<CartSummaryView>> GetAllCarts();
        Task<Guid> SaveCartAsync(Guid userId, SaveCartDto dto);
    }
}