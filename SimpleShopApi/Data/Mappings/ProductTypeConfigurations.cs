using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Data.Mappings
{
    public class ProductTypeConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(80);
            builder.Property(x => x.Description).HasMaxLength(1000);
        }
    }
}
