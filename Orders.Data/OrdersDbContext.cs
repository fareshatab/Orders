using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Orders.Data.Models;

namespace Orders.API.Data
{
    public class OrdersDbContext(DbContextOptions<OrdersDbContext> options) : IdentityDbContext<User>(options)
    {
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            foreach (var fk in builder.Model.GetEntityTypes()
             .SelectMany(e => e.GetForeignKeys())
             .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade))
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
            builder.Entity<OrderItem>().HasKey(x => new { x.OrderId, x.MealId });
           // builder.Entity<BaseEntity>().HasQueryFilter(x => !x.IsDelete);
            builder.Entity<User>().HasQueryFilter(x => !x.IsDelete);
        }
        public DbSet<Resturant> Resturants { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
    }
      
    }
