

using Microsoft.EntityFrameworkCore;

namespace auto.ecom.api.Model
{
    public class AutoDbContext : DbContext
    {
        public AutoDbContext(DbContextOptions<AutoDbContext> options) : base(options) {
        }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                        .HasOne(product => product.Category)
                        .WithMany(category => category.Products)
                        .HasForeignKey(product => product.CategoryId)
                        .IsRequired();

            modelBuilder.Entity<CartItem>()
                        .HasOne(cartItem => cartItem.Cart)
                        .WithMany(cart => cart.Items)
                        .HasForeignKey(cartItem => cartItem.CartId)
                        .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CartItem>()
                .HasOne(cartItem => cartItem.Product)
                .WithMany(product => product.CartItems)
                .HasForeignKey(cartItem => cartItem.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderItem>()
                .HasOne(orderItem => orderItem.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(orderItem => orderItem.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<OrderItem>()
                .HasOne(orderItem => orderItem.Product)
                .WithMany()
                .HasForeignKey(orderItem => orderItem.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CartItem>()
                .HasIndex(cartItem => new
                {
                    cartItem.CartId,
                    cartItem.ProductId
                })
                .IsUnique();
            //Many-to-Many relationship
          /*  modelBuilder.Entity<Student>()
                 .HasMany(student => student.Courses)
                 .WithMany(course => course.Students)
                 .UsingEntity(j => j.ToTable("StudentCourses"));*/
        }
    }
}
