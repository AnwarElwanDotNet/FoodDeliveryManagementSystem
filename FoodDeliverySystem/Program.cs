using DAL.DBContext;
using FoodDeliverySystem.Middlewares;
using FoodDeliverySystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using AppResources.Resources;
using DAL.UserModels;
using Ui.Services;
using Microsoft.Extensions.FileProviders;
using Microsoft.AspNetCore.Mvc.Razor;

var builder = WebApplication.CreateBuilder(args);

#region MVC + Localization
builder.Services.AddLocalization();
builder.Services
    .AddControllersWithViews()
    .AddApplicationPart(typeof(FoodDeliverySystem.EmailTemplates.AssemblyReference).Assembly)
    .AddRazorRuntimeCompilation();
#endregion

#region HttpClient (IMPORTANT FIX )
builder.Services.AddHttpClient("ApiClient", client =>
{
    client.Timeout = TimeSpan.FromMinutes(2);
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});
builder.Services.AddScoped<GenericApiClient>();
builder.Services.AddHttpContextAccessor();
#endregion

#region DbContext ( Identity) 
builder.Services.AddDbContext<FoodContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);
#endregion

#region Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false; 
})
.AddEntityFrameworkStores<FoodContext>()
.AddDefaultTokenProviders();
#endregion

#region Cookie Config
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";

    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;

    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.None;
    options.Cookie.SameSite = SameSiteMode.Lax;
});
#endregion

#region Custom Services
builder.Services.AddSession();
RegisterServciesHelper.RegisteredServices(builder);
#endregion

var app = builder.Build();

#region Exception Handling
if (app.Environment.IsDevelopment())
    app.UseDeveloperExceptionPage();
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
#endregion

app.UseHttpsRedirection();
app.UseStaticFiles();

#region Localization
var supportedCultures = new List<CultureInfo>
{
    new CultureInfo("en"),
    new CultureInfo("ar")
};
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("en"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
});
#endregion

app.UseRouting();
app.UseSession();
app.UseMiddleware<MvcExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "admin",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();