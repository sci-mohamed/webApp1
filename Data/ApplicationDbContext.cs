using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    /// <summary>
    /// الـ DbContext الرئيسي للتطبيق - مسؤول عن الاتصال بقاعدة البيانات
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        /// <summary>
        /// Constructor بياخد الـ options من الـ Dependency Injection
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// جدول الـ Items في قاعدة البيانات
        /// </summary>
        public DbSet<Item> Items { get; set; }

        /// <summary>
        /// بنعمل override للـ OnModelCreating عشان نحدد إعدادات الجداول
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // إعدادات جدول Item
            modelBuilder.Entity<Item>(entity =>
            {
                // تحديد الـ Primary Key
                entity.HasKey(e => e.Id);

                // الاسم مطلوب وأقصى طول 200 حرف
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                // السعر نوعه decimal بدقة 18,2
                entity.Property(e => e.Price)
                    .HasColumnType("decimal(18,2)");

                // الوصف اختياري وأقصى طول 1000 حرف
                entity.Property(e => e.Description)
                    .HasMaxLength(1000);

                // تاريخ الإنشاء - قيمة افتراضية التاريخ الحالي
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETDATE()");

                // تاريخ التحديث - قيمة افتراضية التاريخ الحالي
                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("GETDATE()");

                // Soft Delete Filter - بيخفي العناصر المحذوفة تلقائياً
                entity.HasQueryFilter(e => e.DeletedAt == null);
            });
        }
    }
}
