using Microsoft.AspNetCore.Authorization;
using CMS.Data;
using CMS.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class CategoryProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CategoryProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        // TRANG DANH SÃCH DANH Má»¤C Sáº¢N PHáº¨M
        public async Task<IActionResult> Index()
        {
            var data = await _context.CategoriesProducts.ToListAsync();
            return View(data);
        }

        // FORM THÃŠM Má»šI DANH Má»¤C Sáº¢N PHáº¨M (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Xá»¬ LÃ LÆ¯U DANH Má»¤C Sáº¢N PHáº¨M Má»šI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description")] CategoryProduct categoryProduct)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categoryProduct);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoryProduct);
        }

        // FORM CHá»ˆNH Sá»¬A DANH Má»¤C Sáº¢N PHáº¨M (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var categoryProduct = await _context.CategoriesProducts.FindAsync(id);
            if (categoryProduct == null) return NotFound();

            return View(categoryProduct);
        }

        // Xá»¬ LÃ Cáº¬P NHáº¬T DANH Má»¤C Sáº¢N PHáº¨M (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] CategoryProduct categoryProduct)
        {
            if (id != categoryProduct.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoryProduct);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.CategoriesProducts.Any(e => e.Id == categoryProduct.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(categoryProduct);
        }

        // Xá»¬ LÃ XÃ“A DANH Má»¤C Sáº¢N PHáº¨M
        public async Task<IActionResult> Delete(int id)
        {
            var categoryProduct = await _context.CategoriesProducts.FindAsync(id);
            if (categoryProduct != null)
            {
                _context.CategoriesProducts.Remove(categoryProduct);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
