using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MissTerra.Models;

namespace MissTerra.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Cart → CartItems
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId);

            // Order → OrderItems
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId);

            // CartItem → Product
            builder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId);

            // OrderItem → Product
            builder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId);

            builder.Entity<Product>().HasData(

          new Product
          {
              Id = 1,
              Name = "Sage Lawn ",
              Price = 4999,
              Description = "Premium unstitched lawn frock.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p1.jpg",
              StockQuantity = 25
          },

          new Product
          {
              Id = 2,
              Name = "Blush Embroidered Three Piece",
              Price = 3000,
              Description = "Unstitched three piece lawn suit with chiffon dupatta.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p2.jpg",
              StockQuantity = 15
          },

          new Product
          {
              Id = 3,
              Name = "luxury Lawn",
              Price = 2000,
              Description = "Elegant unstitched three piece with subtle embroidery.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p3.jpg",
              StockQuantity = 20
          },

          new Product
          {
              Id = 4,
              Name = "Rose Pink Festive Three Piece",
              Price = 4999,
              Description = "Luxury unstitched festive lawn collection with embroidered dupatta.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p4.jpg",
              StockQuantity = 18
          },
          new Product
          {
              Id = 5,
              Name = "Sage Lawn ",
              Price = 4999,
              Description = "Premium unstitched lawn frock.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p5.jpg",
              StockQuantity = 25
          },

          new Product
          {
              Id = 6,
              Name = "Blush Embroidered Three Piece",
              Price = 3000,
              Description = "Unstitched three piece lawn suit with chiffon dupatta.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p6.jpg",
              StockQuantity = 15
          },

          new Product
          {
              Id = 7,
              Name = "luxury Lawn",
              Price = 2000,
              Description = "Elegant unstitched three piece with subtle embroidery.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p7.jpg",
              StockQuantity = 20
          },

          new Product
          {
              Id = 8,
              Name = "Rose Pink Festive Three Piece",
              Price = 4999,
              Description = "Luxury unstitched festive lawn collection with embroidered dupatta.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p8.jpg",
              StockQuantity = 18
          },
          new Product
          {
              Id = 9,
              Name = "Sage Lawn ",
              Price = 4999,
              Description = "Premium unstitched lawn frock.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p9.jpg",
              StockQuantity = 25
          },

          new Product
          {
              Id = 10,
              Name = "Blush Embroidered Three Piece",
              Price = 3000,
              Description = "Unstitched three piece lawn suit with chiffon dupatta.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p10.jpg",
              StockQuantity = 15
          },

          new Product
          {
              Id = 11,
              Name = "luxury Lawn",
              Price = 2000,
              Description = "Elegant unstitched three piece green.",
              SuitType = "Three Piece",
              ImageUrl = "/images/p11.jpg",
              StockQuantity = 20
          },

          new Product
          {
              Id = 12,
              Name = "Rose Pink Festive Three Piece",
              Price = 4999,
              Description = "Luxury unstitched festive lawn .",
              SuitType = "Two Piece",
              ImageUrl = "/images/p12.jpg",
              StockQuantity = 18
          }, new Product
          {
              Id = 13,
              Name = "Sage Lawn ",
              Price = 4999,
              Description = "Premium unstitched lawn frock.",
              SuitType = "Two Piece",
              ImageUrl = "/images/p13.jpg",
              StockQuantity = 25
          },

          new Product
          {
              Id = 14,
              Name = "Blush Embroidered Three Piece",
              Price = 3000,
              Description = "Unstitched three piece lawn suit with chiffon dupatta.",
              SuitType = "Two Piece",
              ImageUrl = "/images/p14.jpg",
              StockQuantity = 15
          },

          new Product
          {
              Id = 15,
              Name = "luxury Lawn",
              Price = 2000,
              Description = "Elegant unstitched three piece with subtle embroidery.",
              SuitType = "Two Piece",
              ImageUrl = "/images/p15.jpg",
              StockQuantity = 20
          },

          new Product
          {
              Id = 16,
              Name = "Rose Pink Festive Three Piece",
              Price = 4999,
              Description = "Luxury unstitched festive lawn collection with embroidered dupatta.",
              SuitType = "Two Piece",
              ImageUrl = "/images/p16.jpg",
              StockQuantity = 18
          },
          new Product
          {
              Id = 17,
              Name = "Sage Lawn ",
              Price = 4999,
              Description = "Premium unstitched lawn frock.",
              SuitType = "Two Piece",
              ImageUrl = "/images/p17.jpg",
              StockQuantity = 25
          }
            );
        }
    }
}