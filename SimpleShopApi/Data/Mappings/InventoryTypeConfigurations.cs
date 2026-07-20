using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimpleShopApi.Models.InventoryAgg;

namespace SimpleShopApi.Data.Mappings
{
    public class InventoryTypeConfigurations : IEntityTypeConfiguration<Inventory>
    {
        public void Configure(EntityTypeBuilder<Inventory> builder)
        {
            builder.ToTable("Inventory");
            builder.HasKey(x => x.Id);
            builder.OwnsMany(x => x.InventoryOperations, config =>
            {
                config.HasKey(x => x.Id);
                config.ToTable("InventoryOperations");
                config.Property(x => x.Message).HasMaxLength(60);
                config.WithOwner().HasForeignKey(x => x.InventoryId);
            });
        }

    }
}
