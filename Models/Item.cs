namespace WebApplication1.Models
{
    /// <summary>
    /// الـ Item Model - بيمثل منتج أو عنصر في قاعدة البيانات
    /// </summary>
    public class Item
    {
        /// <summary>
        /// الـ Primary Key - رقم تعريف فريد لكل عنصر
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// اسم العنصر - مطلوب
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// سعر العنصر
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// وصف العنصر - اختياري
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// تاريخ إنشاء العنصر
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// تاريخ آخر تحديث للعنصر
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// تاريخ الحذف (Soft Delete) - لو null يعني العنصر مش محذوف
        /// </summary>
        public DateTime? DeletedAt { get; set; }
    }
}
