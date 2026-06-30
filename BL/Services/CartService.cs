using AutoMapper;
using BL.Contract;
using BL.Dtos;
using DAL.Contracts;
using Domain;

namespace BL.Services
{
    public class CartService : BaseService<TbCart, CartDto>, ICart
    {
        private readonly ITableRepository<TbCart> _repo;
        private readonly ITableRepository<TbCartItem> _cartItemRepo;
        private readonly ITableRepository<TbCartItemOption> _cartItemOptionRepo;
        private readonly IViewRepository<CartSummaryView> _viewRepo;

        public CartService(
            ITableRepository<TbCart> repo,
            ITableRepository<TbCartItem> cartItemRepo,
            ITableRepository<TbCartItemOption> cartItemOptionRepo,
            IViewRepository<CartSummaryView> viewRepository,
            IMapper mapper,
            IUserService userService
        ) : base(repo, mapper, userService)
        {
            _repo = repo;
            _cartItemRepo = cartItemRepo;
            _cartItemOptionRepo = cartItemOptionRepo;
            _viewRepo = viewRepository;
        }

        public async Task<List<CartSummaryView>> GetAllCarts()
        {
            return await _viewRepo.GetAllAsync();
        }

        // ===================== SAVE CART (ONE CALL) =====================
        public async Task<Guid> SaveCartAsync(Guid userId, SaveCartDto dto)
        {
            if (userId == Guid.Empty || dto == null || dto.RestaurantId == Guid.Empty)
                return Guid.Empty;

            // ===== 1. شوف لو فيه cart موجود للـ user والـ restaurant ده =====
            var existingCart = await _repo.GetFirstOrDefault(c =>
                c.UserId == userId &&
                c.RestaurantId == dto.RestaurantId &&
                c.CurrentState == (int)RecordStatus.Active
            );

            Guid cartId;

            if (existingCart != null)
            {
                // كارت موجود → امسح الـ items القديمة
                var oldItems = await _cartItemRepo.GetAllAsync();
                var itemsToDelete = oldItems.Where(i => i.CartId == existingCart.Id).ToList();

                foreach (var oldItem in itemsToDelete)
                {
                    var oldOptions = await _cartItemOptionRepo.GetAllAsync();
                    var optionsToDelete = oldOptions.Where(o => o.CartItemId == oldItem.Id).ToList();

                    foreach (var opt in optionsToDelete)
                        await _cartItemOptionRepo.DeleteAsync(opt.Id);

                    await _cartItemRepo.DeleteAsync(oldItem.Id);
                }

                cartId = existingCart.Id;
            }
            else
            {
                // ===== 2. إنشاء Cart جديد =====
                var newCart = new TbCart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    RestaurantId = dto.RestaurantId,
                    CreatedDate = DateTime.UtcNow,
                    CurrentState = (int)RecordStatus.Active
                };

                await _repo.AddAsync(newCart);
                cartId = newCart.Id;
            }

            // ===== 3. أضف الـ items والـ options =====
            foreach (var item in dto.Items)
            {
                var cartItem = new TbCartItem
                {
                    Id = Guid.NewGuid(),
                    CartId = cartId,
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    CreatedDate = DateTime.UtcNow,
                    CurrentState = (int)RecordStatus.Active
                };

                await _cartItemRepo.AddAsync(cartItem);

                foreach (var optionId in item.OptionIds)
                {
                    var cartItemOption = new TbCartItemOption
                    {
                        Id = Guid.NewGuid(),
                        CartItemId = cartItem.Id,
                        OptionId = optionId,
                        CreatedDate = DateTime.UtcNow,
                        CurrentState = (int)RecordStatus.Active
                    };

                    await _cartItemOptionRepo.AddAsync(cartItemOption);
                }
            }

            return cartId;
        }
    }
}