using eCommerce.Domain.Categories;
using eCommerce.Domain.Options;
using eCommerce.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace eCommerce.Infrastructure.Persistence.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.OwnsOne(p => p.Name, name =>
            {
                name.Property(n => n.Value)
                    .HasColumnName("Name")
                    .IsRequired();
            });

            builder.OwnsOne(p => p.Description, description =>
            {
                description.Property(d => d.Value)
                    .HasColumnName("Description")
                    .IsRequired(false);
            });

            builder.Property(p => p.CategoryIds)
                .HasField("_categoryIds")
                .HasColumnType("integer[]")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.Property(p => p.OptionIds)
                .HasField("_optionIds")
                .HasColumnType("integer[]")
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(p => p.Variants)
                .WithOne()
                .HasForeignKey("ProductId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            builder.Navigation(p => p.Variants)
                .HasField("_variants")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        }
    }
}
