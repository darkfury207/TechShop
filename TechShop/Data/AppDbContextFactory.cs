using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TechShop.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // ВНИМАНИЕ: Замени "ТВОЙ_ПАРОЛЬ" на реальный пароль от PostgreSQL!
            // Порт и имя базы данных (MyShopDb) уже прописаны.
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=MyShopDb;Username=postgres;Password=project1");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}