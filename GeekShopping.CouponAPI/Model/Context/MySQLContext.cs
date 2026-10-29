using Microsoft.EntityFrameworkCore;

namespace GeekShopping.CouponAPI.Model.Context
{
    public class MySQLContext : DbContext
    {
        public MySQLContext() { }
        public MySQLContext(DbContextOptions<MySQLContext> options) : base(options) { }

        public DbSet<Coupon> Coupons { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Coupon>().HasData(
                new Coupon
                {
                    Id = 1,
                    CouponCode = "10OFF",
                    DiscountAmount = 10.0m
                },
                new Coupon
                {
                    Id = 2,
                    CouponCode = "15OFF",
                    DiscountAmount = 15.0m
                },
                new Coupon
                {
                    Id = 3,
                    CouponCode = "20OFF",
                    DiscountAmount = 20.0m
                }
            );
        }
    }
}