using Microsoft.EntityFrameworkCore;
using SimpleShopApi.Data.Mappings;
using SimpleShopApi.Models.InventoryAgg;
using SimpleShopApi.Models.ProductPictureAgg;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;

namespace SimpleShopApi.Data
{
    public class ShopContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductPicture> ProductPictures { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<Inventory> Inventories { get; set; }


        public ShopContext(DbContextOptions options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ProductTypeConfigurations).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
