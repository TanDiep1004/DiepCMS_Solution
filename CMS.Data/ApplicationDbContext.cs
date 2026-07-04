using CMS.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace CMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        // 1. SỬA LỖI: Bổ sung <ApplicationDbContext> vào DbContextOptions để Program.cs nhận diện chính xác
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // 2. DANH SÁCH CÁC BẢNG DỮ LIỆU (DbSet)
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Post> Posts { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;
        public DbSet<CategoryProduct> CategoriesProducts { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Customer> Customers { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderDetail> OrderDetails { get; set; } = null!;
        public DbSet<Banner> Banners { get; set; } = null!;

        // 3. CẤU HÌNH BỔ SUNG (Giúp Migration mượt mà, không lo lỗi khóa chính/khóa ngoại)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Cấu hình khóa chính kép cho bảng OrderDetail nếu bạn thiết kế nó gồm (OrderId, ProductId)
            // modelBuilder.Entity<OrderDetail>()
            //     .HasKey(od => new { od.OrderId, od.ProductId });

            // (Tùy chọn) Nếu bảng trung gian CategoryProduct cũng dùng khóa kép:
            // modelBuilder.Entity<CategoryProduct>().HasKey(cp => new { cp.CategoryId, cp.ProductId });
        }
    }
}