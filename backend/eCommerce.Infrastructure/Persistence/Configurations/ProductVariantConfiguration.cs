using eCommerce.Domain.Options;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCommerce.Infrastructure.Persistence.Configurations
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasKey(pv => pv.Id);

            builder.HasIndex("ProductId", "Sku")
                .IsUnique();

            builder.Property(x => x.Version)
                .IsRowVersion();

            builder.Property(pv => pv.Sku)
                .HasConversion(
                    sku => sku.Value,
                    value => new Sku(value))
                .HasColumnName("Sku")
                .HasMaxLength(64)
                .IsRequired();

            builder.Property(pv => pv.StockQuantity)
                .HasConversion(
                    stock => stock.Value,
                    value => new StockQuantity(value))
                .HasColumnName("StockQuantity")
                .IsRequired();

            builder.OwnsOne(pv => pv.Price, money =>
            {
                money.Property(m => m.Amount)
                    .HasColumnName("Price")
                    .HasPrecision(18, 2)
                    .IsRequired();
            });

            builder.Property(pv => pv.OptionValueIds)
                .HasField("_optionValueIds")
                .HasColumnType("integer[]")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.OwnsMany(
                pv => pv.Pictures,
                pictureBuilder =>
                {
                    pictureBuilder.ToJson();
                });
            builder.Navigation(pv => pv.Pictures)
                .HasField("_pictures");
        }
    }
}
