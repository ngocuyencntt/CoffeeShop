using CoffeeShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShop.Data
{
    public class CoffeeshopDbContext : DbContext
    {
        public CoffeeshopDbContext(DbContextOptions<CoffeeshopDbContext> options) : base(options) { }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShoppingCartItem> ShoppingCartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Black Diamond Coffee",
                    Price = 25,
                    Detail = "Lorem ipsum dolor sit amet.",
                    ImageUrl = "/assets/images/jeremy-yap-jn-hagwe4yw-unsplash-815x1223.jpg"
                },
                new Product
                {
                    Id = 2,
                    Name = "The Roasted Bean",
                    Price = 35,
                    Detail = "Lorem ipsum dolor sit amet.",
                    ImageUrl = "/assets/images/nathan-dumlao-nbjho6wmrww-unsplash-815x1223.jpg"
                },
                new Product
                {
                    Id = 3,
                    Name = "Beanery Espresso",
                    Price = 45,
                    Detail = "Lorem ipsum dolor sit amet.",
                    ImageUrl = "/assets/images/mohammad-amirahmadi-tk2ifgn60xo-unsplash-815x1019.jpg"
                },
                new Product
                {
                    Id = 4,
                    Name = "Americano",
                    Price = 25,
                    Detail = "Lorem ipsum dolor sit amet.",
                    ImageUrl = "/assets/images/anna-bratiychuk-3w2aurzeesu-unsplash-815x1223.jpg"
                },
                new Product
                {
                    Id = 5,
                    Name = "Mocha",
                    Price = 35,
                    Detail = "Lorem ipsum dolor sit amet.",
                    ImageUrl = "/assets/images/tetiana-shyshkina-4lqjr8gu-bg-unsplash-815x1222.jpg"
                },
                new Product
                {
                    Id = 6,
                    Name = "French Press",
                    Price = 55,
                    Detail = "Lorem ipsum dolor sit amet.",
                    ImageUrl = "/assets/images/giancarlo-duarte-rthw0pwclhw-unsplash-815x543.jpg"
                }
            );
        }
    }
}