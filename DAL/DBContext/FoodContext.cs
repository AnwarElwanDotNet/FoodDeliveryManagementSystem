using DAL.UserModels;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace DAL.DBContext
{
    public class FoodContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public FoodContext(DbContextOptions<FoodContext> options)
            : base(options)
        {
        }

        // ================= DBSets =================
        public DbSet<TbAddress> TbAddress { get; set; }
        public DbSet<TbCart> TbCart { get; set; }
        public DbSet<TbCartItem> TbCartItem { get; set; }
        public DbSet<TbCartItemOption> TbCartItemOption { get; set; }
        public DbSet<TbCategory> TbCategory { get; set; }
        public DbSet<TbDriver> TbDriver { get; set; }
        public DbSet<TbMenuItem> TbMenuItem { get; set; }
        public DbSet<TbMenuItemOption> TbMenuItemOption { get; set; }
        public DbSet<TbOption> TbOption { get; set; }
        public DbSet<TbOrder> TbOrder { get; set; }
        public DbSet<TbOrderItem> TbOrderItem { get; set; }
        public DbSet<TbPayment> TbPayment { get; set; }
        public DbSet<TbRestaurant> TbRestaurant { get; set; }
        public DbSet<TbRestaurantCategory> TbRestaurantCategory { get; set; }
        public DbSet<TbRating> TbRating { get; set; }
        public DbSet<TbImage> TbImage { get; set; }
        public virtual DbSet<TbRefreshTokens> TbRefreshTokens { get; set; }


        // ================= VIEWS =================
        public DbSet<CartSummaryView> CartSummaryView { get; set; }
        public DbSet<VwMenuItem> VwMenuItems { get; set; }
        public DbSet<VwOrder> VwOrder { get; set; }
        public DbSet<VwPayment> VwPayments { get; set; }
        public DbSet<VwRating> VwRating { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // =====================================================
            // 🛒 CART ITEM
            // =====================================================
            builder.Entity<TbCartItem>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.TbCart)
                    .WithMany(x => x.TbCartItem)
                    .HasForeignKey(x => x.CartId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.TbMenuItem)
                    .WithMany(x => x.TbCartItem)
                    .HasForeignKey(x => x.MenuItemId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.CartId);
            });

            // =====================================================
            // 🛒 CART ITEM OPTION
            // =====================================================
            builder.Entity<TbCartItemOption>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.TbCartItem)
                    .WithMany(x => x.TbCartItemOption)
                    .HasForeignKey(x => x.CartItemId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.TbOption)
                    .WithMany(x => x.TbCartItemOption)
                    .HasForeignKey(x => x.OptionId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.CartItemId);
            });





            builder.Entity<TbRestaurantCategory>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne(x => x.TbRestaurant)
                    .WithMany(r => r.TbRestaurantCategory)
                    .HasForeignKey(x => x.RestaurantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.TbCategory)
                    .WithMany(c => c.TbRestaurantCategory)
                    .HasForeignKey(x => x.CategoryId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(x => x.RestaurantId);
                entity.HasIndex(x => x.CategoryId);
            });

            builder.Entity<TbMenuItemOption>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.ExtraPrice).HasPrecision(18, 2);

                entity.HasOne(x => x.TbMenuItem)
                    .WithMany(m => m.TbMenuItemOption)
                    .HasForeignKey(x => x.MenuItemId);

                entity.HasOne(x => x.TbOption)
                    .WithMany(o => o.TbMenuItemOption)
                    .HasForeignKey(x => x.OptionId);

                entity.HasIndex(x => x.MenuItemId);
                entity.HasIndex(x => x.OptionId);
            });

            builder.Entity<TbOrderItem>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.PriceAtTime).HasPrecision(18, 2);

                entity.HasOne(x => x.TbOrder)
                    .WithMany(x => x.TbOrderItem)
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.TbMenuItem)
                    .WithMany(x => x.TbOrderItem)
                    .HasForeignKey(x => x.MenuItemId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // =====================================================
            // 🔐 IDENTITY USER
            // =====================================================
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.Property(x => x.Phone).HasMaxLength(20);
                entity.HasIndex(x => x.Phone);
            });

            // =====================================================
            // 📍 ADDRESS
            // =====================================================
            builder.Entity<TbAddress>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne<ApplicationUser>()
                    .WithMany(x => x.TbAddress)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.UserId);
            });

            // =====================================================
            // 🛒 CART
            // =====================================================
            builder.Entity<TbCart>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne<ApplicationUser>()
                    .WithMany(x => x.TbCart)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.TbRestaurant)
                    .WithMany(x => x.TbCart)
                    .HasForeignKey(x => x.RestaurantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.UserId);
                entity.HasIndex(x => x.RestaurantId);
            });

            // =====================================================
            // 🛵 DRIVER
            // =====================================================
            builder.Entity<TbDriver>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.HasOne<ApplicationUser>()
                    .WithMany(x => x.TbDriver)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.Phone);
                entity.HasIndex(x => x.UserId);
                entity.HasIndex(x => x.IsOnline);
            });

            // =====================================================
            // 🍔 MENU ITEM
            // =====================================================
            builder.Entity<TbMenuItem>(entity =>
            {
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Price).HasPrecision(18, 2);

                entity.HasOne(x => x.TbCategory)
                    .WithMany(x => x.TbMenuItem)
                    .HasForeignKey(x => x.CategoryId);

                entity.HasOne(x => x.TbRestaurant)
                    .WithMany(x => x.TbMenuItem)
                    .HasForeignKey(x => x.RestaurantId);
            });

            builder.Entity<TbMenuItemOption>(entity =>
            {
                entity.Property(x => x.ExtraPrice).HasPrecision(18, 2);

                entity.HasOne(x => x.TbMenuItem)
                    .WithMany(x => x.TbMenuItemOption)
                    .HasForeignKey(x => x.MenuItemId);

                entity.HasOne(x => x.TbOption)
                    .WithMany(x => x.TbMenuItemOption)
                    .HasForeignKey(x => x.OptionId);
            });

            // =====================================================
            // 🧾 ORDER (FIXED CORE RELATIONS)
            // =====================================================
            builder.Entity<TbOrder>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.SubTotal).HasPrecision(18, 2);
                entity.Property(x => x.DeliveryFee).HasPrecision(18, 2);
                entity.Property(x => x.TotalPrice).HasPrecision(18, 2);

                entity.HasOne<ApplicationUser>()
                    .WithMany(x => x.TbOrder)
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.TbRestaurant)
                    .WithMany(x => x.TbOrder)
                    .HasForeignKey(x => x.RestaurantId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.TbDriver)
                    .WithMany(x => x.TbOrder)
                    .HasForeignKey(x => x.DriverId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.TbAddress)
                    .WithMany(x => x.TbOrder)
                    .HasForeignKey(x => x.AddressId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // =====================================================
            // 💳 PAYMENT
            // =====================================================
            builder.Entity<TbPayment>(entity =>
            {
                entity.Property(x => x.Amount).HasPrecision(18, 2);

                entity.HasOne(x => x.TbOrder)
                    .WithMany(x => x.TbPayment)
                    .HasForeignKey(x => x.OrderId);
            });

            // =====================================================
            // ⭐ RATING
            // =====================================================
            builder.Entity<TbRating>(entity =>
            {
                entity.HasIndex(x => new { x.UserId, x.OrderId }).IsUnique();

                entity.HasOne<ApplicationUser>()
                   .WithMany(x => x.TbRating)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.TbOrder)
                    .WithMany(x => x.TbRating)
                    .HasForeignKey(x => x.OrderId);

                entity.HasOne(x => x.TbRestaurant)
                    .WithMany(x => x.TbRating)
                    .HasForeignKey(x => x.RestaurantId);
            });

            // =====================================================
            // 🏪 RESTAURANT
            // =====================================================
            builder.Entity<TbRestaurant>(entity =>
            {
                entity.Property(x => x.Rating).HasPrecision(3, 2);
            });

            // =====================================================
            // 🖼 IMAGE
            // =====================================================
            builder.Entity<TbImage>(entity =>
            {
                entity.HasIndex(x => new { x.EntityType, x.EntityId });
            });


            builder.Entity<TbRefreshTokens>(entity =>
            {
                // Set Id as Guid and configure it as the primary key
                entity.HasKey(e => e.Id);

                // Set default value for Id as Guid
                entity.Property(e => e.Id).HasDefaultValueSql("NEWID()");

                // Configure CurrentState as an integer (e.g., 0 = Active, 1 = Revoked)
                entity.Property(e => e.CurrentState)
                    .HasDefaultValue(1) // Set default value to 0 (active)
                    .IsRequired();

                // Configure CreatedBy, CreatedDate, UpdatedBy, and UpdatedDate
                entity.Property(e => e.CreatedBy).IsRequired();
                entity.Property(e => e.CreatedDate).IsRequired().HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.UpdatedDate).HasDefaultValueSql("GETDATE()");
            });

            // =====================================================
            // 📊 VIEWS
            // =====================================================
            builder.Entity<VwMenuItem>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vwMenuItems");
            });

            builder.Entity<VwOrder>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("VwOrder");
            });

            builder.Entity<CartSummaryView>(entity =>
            {
                entity.HasNoKey();
                entity.ToView("vw_CartSummary");
            });

            builder.Entity<VwPayment>()
            .HasNoKey()
            .ToView("VwPayment");

            builder.Entity<VwRating>()
            .HasNoKey()
            .ToView("VwRating");
        }
    }
}