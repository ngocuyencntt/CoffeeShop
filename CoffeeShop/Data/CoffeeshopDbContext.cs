using CoffeeShop.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Data
{
    public class CoffeeshopDbContext : IdentityDbContext
    {
        public CoffeeshopDbContext(DbContextOptions<CoffeeshopDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<Order> Order {  get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Black Diamond Coffee",
                    Price = 25,
                    IsTrendingProduct = true,
                    Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.",
                    ImageUrl = "/assets/images/jeremy-yap-jn-hagwe4yw-unsplash-815x1223.jpg"
                },
                new Product
                {
                    Id = 2,
                    Name = "The Roasted Bean",
                    Price = 35,
                    IsTrendingProduct = true,
                    Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.",
                    ImageUrl = "/assets/images/nathan-dumlao-nbjho6wmrww-unsplash-815x1223.jpg"
                },
                new Product
                {
                    Id = 3,
                    Name = "Beanery Espresso",
                    Price = 45,
                    IsTrendingProduct = true,
                    Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.",
                    ImageUrl = "/assets/images/mohammad-amirahmadi-tk2ifgn60xo-unsplash-815x1019.jpg"
                },
                new Product
                {
                    Id = 4,
                    Name = "Americano",
                    Price = 25,
                    IsTrendingProduct = true,
                    Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.",
                    ImageUrl = "/assets/images/anna-bratiychuk-3w2aurzeesu-unsplash-815x1223.jpg"
                },
                new Product
                {
                    Id = 5,
                    Name = "Mocha",
                    Price = 35,
                    IsTrendingProduct = true,
                    Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.",
                    ImageUrl = "/assets/images/tetiana-shyshkina-4lqjr8gu-bg-unsplash-815x1222.jpg"
                },
                new Product
                {
                    Id = 6,
                    Name = "French Press",
                    Price = 55,
                    IsTrendingProduct = true,
                    Detail = "Lorem ipsum dolor sit amet, consectetur adipiscing\r\n                            elit. Proin euismod, velit vel bibendum bibendum, quam velit dictum nibh, quis facilisis\r\n                            lorem sem eget ante. Aliquam erat volutpat. Integer id semper leo. Sed tincidunt enim eget\r\n                            nulla varius, et tincidunt mauris ornare. Sed aliquet aliquet risus, vitae accumsan ligula\r\n                            congue eu. Sed euismod, risus a faucibus tempus, est erat malesuada augue, euismod euismod\r\n                            massa quam a magna. Integer id ante id ipsum tincidunt bibendum. Sed euismod, risus a\r\n                            faucibus tempus, est erat malesuada augue, euismod euismod massa quam a magna.",
                    ImageUrl = "/assets/images/giancarlo-duarte-rthw0pwclhw-unsplash-815x543.jpg"
                }
            );
        }
    }
}