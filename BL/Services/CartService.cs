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
        private readonly ITableRepository<TbOption> _optionRepo; 
        private readonly IUserService _userService;
        public CartService(
            ITableRepository<TbCart> repo,
            ITableRepository<TbCartItem> cartItemRepo,
            ITableRepository<TbCartItemOption> cartItemOptionRepo,
            IViewRepository<CartSummaryView> viewRepository,
            ITableRepository<TbOption> optionRepo, 
            IMapper mapper,
            IUserService userService
        ) : base(repo, mapper, userService)
        {
            _repo = repo;
            _cartItemRepo = cartItemRepo;
            _cartItemOptionRepo = cartItemOptionRepo;
            _viewRepo = viewRepository;
            _optionRepo = optionRepo; 
            _userService = userService;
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

            var existingCart = await _repo.GetFirstOrDefaultAsync(c =>
                c.UserId == userId &&
                c.RestaurantId == dto.RestaurantId &&
                c.CurrentState == (int)RecordStatus.Active
            );

            Guid cartId;

            if (existingCart != null)
            {
                var oldItems = await _cartItemRepo.GetListAsync(i => i.CartId == existingCart.Id);

                foreach (var oldItem in oldItems)
                {
                    var oldOptions = await _cartItemOptionRepo.GetListAsync(o => o.CartItemId == oldItem.Id);

                    foreach (var opt in oldOptions)
                        await _cartItemOptionRepo.DeleteAsync(opt.Id);

                    await _cartItemRepo.DeleteAsync(oldItem.Id);
                }

                cartId = existingCart.Id;
            }
            else
            {
                var newCart = new TbCart
                {
                    Id = Guid.NewGuid(),
                    UserId = userId,
                    RestaurantId = dto.RestaurantId,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = userId,
                    CurrentState = (int)RecordStatus.Active
                };
                var UserId = _userService.GetLoggedInUser();
                await _repo.AddAsync(newCart, UserId);
                cartId = newCart.Id;
            }

            foreach (var item in dto.Items)
            {
                var cartItem = new TbCartItem
                {
                    Id = Guid.NewGuid(),
                    CartId = cartId,
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    CreatedDate = DateTime.UtcNow,
                    CreatedBy = userId,
                    CurrentState = (int)RecordStatus.Active
                };
                var UserId = _userService.GetLoggedInUser();
                await _cartItemRepo.AddAsync(cartItem, UserId);

                foreach (var optionId in item.OptionIds)
                {
                    var optionExists = await _optionRepo.GetByIdAsync(optionId);
                    if (optionExists != null)
                    {
                        var cartItemOption = new TbCartItemOption
                        {
                            Id = Guid.NewGuid(),
                            CartItemId = cartItem.Id,
                            OptionId = optionId,
                            CreatedDate = DateTime.UtcNow,
                            CreatedBy = userId,
                            CurrentState = (int)RecordStatus.Active
                        };

                        await _cartItemOptionRepo.AddAsync(cartItemOption, UserId);
                    }
                    else
                    {
                        Console.WriteLine($"⚠️ OptionId {optionId} not found in database. Skipping...");
                    }
                }
            }

            return cartId;
        }
    }
}