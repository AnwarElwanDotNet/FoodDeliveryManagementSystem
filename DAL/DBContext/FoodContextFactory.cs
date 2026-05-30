using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DAL.DBContext
{
    public class FoodContextFactory : IDesignTimeDbContextFactory<FoodContext>
    {
        public FoodContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FoodContext>();

            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=FoodDeliveryLive;Trusted_Connection=True;TrustServerCertificate=True;");

            return new FoodContext(optionsBuilder.Options);
        }
    }
}