using AutoMapper;
using BL.Contract;
using BL.Services;
using BL.Services.Payment;
using DAL.Contracts;
using DAL.DBContext;
using DAL.Repositories;
using DAL.UserModels;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Ui.Services;

namespace FoodDeliverySystem.Services
{
    public static class RegisterServciesHelper
    {
        public static void RegisteredServices(WebApplicationBuilder builder)
        {

            #region AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            #endregion

            #region Repositories
            builder.Services.AddScoped(typeof(ITableRepository<>), typeof(TableRepository<>));
            builder.Services.AddScoped(typeof(IViewRepository<>), typeof(ViewRepository<>));
            builder.Services.AddScoped<ITableRepository<TbOption>, TableRepository<TbOption>>();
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
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IEmailSender, EmailSender>();
            builder.Services.AddHttpClient<ITranslationService, TranslationService>();
            builder.Services.AddScoped<IRefreshTokens, RefreshTokenService>();
            builder.Services.AddScoped<IRefreshTokenRetriver, RefreshTokenRetriverService>();
            builder.Services.AddScoped<CurrentUserService>();

            // ============================================================
            // PAYMENT GATEWAYS 
            // ============================================================
            builder.Services.AddHttpClient<PayPalGateway>();
            builder.Services.AddHttpClient<PaymobGateway>();
            builder.Services.AddScoped<PaymentFactory>();
            #endregion
        }
    }
}