using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models;

namespace SimpleShopApi.Data.Mappings
{
    public class ProductCategoryTypeConfigurations : IEntityTypeConfiguration<ProductCategory>
    {
        public void Configure(EntityTypeBuilder<ProductCategory> builder)
        {
            builder.ToTable("ProductCategories");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).HasMaxLength(80);
        }
    }
}
