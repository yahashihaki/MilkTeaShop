using System.Data.Entity;
namespace MilkTeaShop.Models {
    public class ShopDbContext : DbContext {
        static ShopDbContext() { Database.SetInitializer<ShopDbContext>(null); }
        public ShopDbContext() : base("MilkTeaDb") { }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        protected override void OnModelCreating(DbModelBuilder b) {
            b.Entity<Order>().HasMany(x=>x.Details).WithRequired(x=>x.Order)
                .HasForeignKey(x=>x.OrderId).WillCascadeOnDelete(false);
            base.OnModelCreating(b);
        }
    }
}
