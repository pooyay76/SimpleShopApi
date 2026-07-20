using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleShopApi.Models.ProductPictureAgg;

namespace SimpleShopApi.Data.Mappings
{
    public class ProductPictureTypeConfigurations : IEntityTypeConfiguration<ProductPicture>
    {
        public void Configure(EntityTypeBuilder<ProductPicture> builder)
        {
            builder.ToTable("ProductPicturess");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PictureUrl).HasMaxLength(255);
            builder.HasOne(x => x.Product).WithMany(x => x.ProductPictures)
                .HasForeignKey(x => x.ProductId).IsRequired(false);
        }
    }
}
