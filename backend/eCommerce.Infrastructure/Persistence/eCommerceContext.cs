using Microsoft.EntityFrameworkCore;
using eCommerce.Application.Interfaces;
using eCommerce.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using eCommerce.Domain.Order;
using eCommerce.Domain.Carts;
using eCommerce.Domain.Categories;
using eCommerce.Domain.Options;
using eCommerce.Domain.Products;
using eCommerce.Domain.Products.ProductVariants;

namespace eCommerce.Infrastructure.Persistence
{
    public class eCommerceContext(
        DbContextOptions<eCommerceContext> options)
        : IdentityDbContext<ApplicationUser>(options), 
        IUnitOfWork
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(eCommerceContext).Assembly);
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<OptionValue> OptionValues { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
}