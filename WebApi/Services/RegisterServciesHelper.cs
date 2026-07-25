using AutoMapper;
using BL.Contract;
using BL.Services;
using BL.Services.Payment;
using DAL.Contracts;
using DAL.DBContext;
using DAL.Repositories;
using DAL.UserModels;
using Domain;
using FoodDeliverySystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using WebApi.Services;

namespace WebApi.Services
{
    public static class RegisterServciesHelper
    {
        public static void RegisteredServices(WebApplicationBuilder builder)
        {
            #region DbContext
            builder.Services.AddDbContext<FoodContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );
            #endregion

            #region Identity (CLEAN API SETUP - FIXED)
            builder.Services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Password.RequiredLength = 6;
                    options.Password.RequireNonAlphanumeric = false;
                    options.User.RequireUniqueEmail = true;
                })
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<FoodContext>()
                .AddSignInManager()
                .AddRoleManager<RoleManager<IdentityRole<Guid>>>()
                .AddDefaultTokenProviders();
            #endregion

            #region AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            #endregion

            #region Repositories
            builder.Services.AddScoped(typeof(ITableRepository<>), typeof(TableRepository<>));
            builder.Services.AddScoped(typeof(IViewRepository<>), typeof(ViewRepository<>));
            #endregion

            #region Base Service
            builder.Services.AddScoped(typeof(IBaseService<,>), typeof(BaseService<,>));
            #endregion

            #region Image Service
            builder.Services.AddScoped<IImage, ImageService>(sp =>
            {
                var env = sp.GetRequiredService<IWebHostEnvironment>();
                var repo = sp.GetRequiredService<ITableRepository<TbImage>>();
                var mapper = sp.GetRequiredService<IMapper>();
                var UserService = sp.GetRequiredService<IUserService>();

                return new ImageService(repo, mapper, env.WebRootPath, UserService);
            });
            #endregion

            #region Domain Services
            builder.Services.AddScoped<IAddress, AddressService>();
            builder.Services.AddScoped<ICartItemOption, CartItemOptionService>();
            builder.Services.AddScoped<ICartItem, CartItemService>();
            builder.Services.AddScoped<ICart, CartService>();
            builder.Services.AddScoped<ICategory, CategoryService>();
            builder.Services.AddScoped<IDriver, DriverService>();
            builder.Services.AddScoped<IMenuItemOption, MenuItemOptionService>();
            builder.Services.AddScoped<IMenuItem, MenuItemService>();
            builder.Services.AddScoped<IOption, OptionService>();
            builder.Services.AddScoped<IOrderItem, OrderItemService>();
            builder.Services.AddScoped<Iorder, OrderService>();
            builder.Services.AddScoped<IPayment, PaymentService>();
            builder.Services.AddScoped<IRating, RatingService>();
            builder.Services.AddScoped<IRestaurantCategory, RestaurantCategoryService>();
            builder.Services.AddScoped<IRestaurant, RestaurantService>();
            builder.Services.AddScoped<IRefreshTokens, RefreshTokenService>();
            builder.Services.AddScoped<IRefreshTokenRetriver, RefreshTokenRetriverService>();
            #endregion

            #region Auth Services
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<TokenService>();
            builder.Services.AddScoped<BL.Contract.IEmailSender, EmailSender>();
            builder.Services.AddHttpClient<ITranslationService, TranslationService>();
            #endregion

            #region PAYMENT GATEWAYS (مثل القديم بالضبط)
            builder.Services.AddHttpClient<PayPalGateway>();
            builder.Services.AddHttpClient<PaymobGateway>();
            builder.Services.AddScoped<PaymentFactory>();
            #endregion
        }
    }
}