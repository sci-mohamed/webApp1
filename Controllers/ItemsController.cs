using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    /// <summary>
    /// Controller للتعامل مع الـ Items - عمليات CRUD كاملة
    /// </summary>
    public class ItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Constructor - بيحقن الـ DbContext من الـ DI
        /// </summary>
        public ItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// GET: Items - عرض كل الـ Items
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.ToListAsync();
            return View(items);
        }

        /// <summary>
        /// GET: Items/Details/5 - عرض تفاصيل Item معين
        /// </summary>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var item = await _context.Items.FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        /// <summary>
        /// GET: Items/Create - عرض صفحة إضافة Item جديد
        /// </summary>
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// POST: Items/Create - حفظ Item جديد في الـ Database
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Price,Description")] Item item)
        {
            if (ModelState.IsValid)
            {
                item.CreatedAt = DateTime.Now;
                item.UpdatedAt = DateTime.Now;
                _context.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        /// <summary>
        /// GET: Items/Edit/5 - عرض صفحة تعديل Item
        /// </summary>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var item = await _context.Items.FindAsync(id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        /// <summary>
        /// POST: Items/Edit/5 - حفظ التعديلات على Item
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Price,Description,CreatedAt")] Item item)
        {
            if (id != item.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    item.UpdatedAt = DateTime.Now;
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemExists(item.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }

        /// <summary>
        /// GET: Items/Delete/5 - عرض صفحة تأكيد الحذف
        /// </summary>
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var item = await _context.Items.FirstOrDefaultAsync(m => m.Id == id);

            if (item == null)
                return NotFound();

            return View(item);
        }

        /// <summary>
        /// POST: Items/Delete/5 - حذف Item (Soft Delete)
        /// </summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);

            if (item != null)
            {
                // Soft Delete - بنحط تاريخ الحذف بدل ما نمسح فعلياً
                item.DeletedAt = DateTime.Now;
                _context.Update(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// التحقق من وجود Item
        /// </summary>
        private bool ItemExists(int id)
        {
            return _context.Items.Any(e => e.Id == id);
        }
    }
}
