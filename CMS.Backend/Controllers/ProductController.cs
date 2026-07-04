using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CMS.Data.Entities;
using CMS.Data;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ============================================================
        // TRANG DANH SÃCH Sáº¢N PHáº¨M
        // ============================================================
        public async Task<IActionResult> Index(int? categoryId, int page = 1)
        {
            int pageSize = 5; // Hiển thị 5 sản phẩm 1 trang cho dễ thấy phân trang
            var query = _context.Products.Include(p => p.CategoryProduct).AsQueryable();
            
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryProductId == categoryId.Value);
                ViewBag.SelectedCategory = categoryId.Value;
            }
            
            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            
            var products = await query
                .OrderByDescending(p => p.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
                
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            
            // Lấy danh sách danh mục để làm Dropdown filter
            var categories = await _context.CategoriesProducts.ToListAsync();
            categories.Insert(0, new CategoryProduct { Id = 0, Name = "-- Tất cả danh mục --" });
            ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId ?? 0);
            
            return View(products);
        }

        // ============================================================
        // Má»ž FORM THÃŠM Má»šI Sáº¢N PHáº¨M (GET)
        // ============================================================
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.CategoryProductId = new SelectList(_context.CategoriesProducts, "Id", "Name");
            return View();
        }

        // ============================================================
        // Xá»¬ LÃ LÆ¯U Sáº¢N PHáº¨M Má»šI (POST) - há»— trá»£ upload áº£nh tá»« mÃ¡y
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,Name,Description,Price,StockQuantity,CategoryProductId")] Product product,
            IFormFile? imageFile)
        {
            ModelState.Remove("CategoryProduct");
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                // Xá»­ lÃ½ upload áº£nh náº¿u ngÆ°á»i dÃ¹ng cÃ³ chá»n file
                if (imageFile != null && imageFile.Length > 0)
                {
                    var savedPath = await SaveImageAsync(imageFile);
                    if (savedPath == null)
                    {
                        ModelState.AddModelError("imageFile", "File áº£nh khÃ´ng há»£p lá»‡ hoáº·c vÆ°á»£t quÃ¡ 5MB.");
                        ViewBag.CategoryProductId = new SelectList(_context.CategoriesProducts, "Id", "Name", product.CategoryProductId);
                        return View(product);
                    }
                    product.ImageUrl = savedPath;
                }

                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryProductId = new SelectList(_context.CategoriesProducts, "Id", "Name", product.CategoryProductId);
            return View(product);
        }

        // ============================================================
        // Má»ž FORM CHá»ˆNH Sá»¬A Sáº¢N PHáº¨M (GET)
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewBag.CategoryProductId = new SelectList(_context.CategoriesProducts, "Id", "Name", product.CategoryProductId);
            return View(product);
        }

        // ============================================================
        // Xá»¬ LÃ LÆ¯U Cáº¬P NHáº¬T Sáº¢N PHáº¨M (POST) - há»— trá»£ upload áº£nh má»›i hoáº·c giá»¯ áº£nh cÅ©
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Description,Price,StockQuantity,ImageUrl,CategoryProductId")] Product product,
            IFormFile? imageFile)
        {
            if (id != product.Id) return NotFound();

            ModelState.Remove("CategoryProduct");

            if (ModelState.IsValid)
            {
                // Náº¿u ngÆ°á»i dÃ¹ng chá»n file áº£nh má»›i â†’ upload vÃ  cáº­p nháº­t Ä‘Æ°á»ng dáº«n
                if (imageFile != null && imageFile.Length > 0)
                {
                    var savedPath = await SaveImageAsync(imageFile);
                    if (savedPath == null)
                    {
                        ModelState.AddModelError("imageFile", "File áº£nh khÃ´ng há»£p lá»‡ hoáº·c vÆ°á»£t quÃ¡ 5MB.");
                        ViewBag.CategoryProductId = new SelectList(_context.CategoriesProducts, "Id", "Name", product.CategoryProductId);
                        return View(product);
                    }

                    // XÃ³a áº£nh cÅ© trong thÆ° má»¥c uploads (náº¿u lÃ  file local, khÃ´ng pháº£i URL ngoÃ i)
                    DeleteOldImage(product.ImageUrl);

                    product.ImageUrl = savedPath;
                }
                // Náº¿u khÃ´ng chá»n file má»›i â†’ giá»¯ nguyÃªn ImageUrl cÅ© (Ä‘Ã£ bind tá»« hidden input)

                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == product.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoryProductId = new SelectList(_context.CategoriesProducts, "Id", "Name", product.CategoryProductId);
            return View(product);
        }

        // ============================================================
        // Xá»¬ LÃ XÃ“A Sáº¢N PHáº¨M
        // ============================================================
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // XÃ³a file áº£nh liÃªn quan (náº¿u lÃ  file local)
                DeleteOldImage(product.ImageUrl);
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // ============================================================
        // HELPER: LÆ°u file áº£nh vÃ o thÆ° má»¥c wwwroot/uploads
        // ============================================================
        private async Task<string?> SaveImageAsync(IFormFile file)
        {
            // Kiá»ƒm tra loáº¡i file
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext)) return null;

            // Kiá»ƒm tra dung lÆ°á»£ng tá»‘i Ä‘a 5MB
            if (file.Length > 5 * 1024 * 1024) return null;

            // Äáº£m báº£o thÆ° má»¥c uploads tá»“n táº¡i
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            // Táº¡o tÃªn file unique Ä‘á»ƒ trÃ¡nh trÃ¹ng
            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Tráº£ vá» Ä‘Æ°á»ng dáº«n tÆ°Æ¡ng Ä‘á»‘i Ä‘á»ƒ lÆ°u vÃ o DB
            return "/uploads/" + uniqueFileName;
        }

        // ============================================================
        // HELPER: XÃ³a file áº£nh cÅ© trong thÆ° má»¥c uploads
        // ============================================================
        private void DeleteOldImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;
            // Chá»‰ xÃ³a náº¿u lÃ  file local (báº¯t Ä‘áº§u báº±ng /uploads/)
            if (!imageUrl.StartsWith("/uploads/")) return;

            var oldFilePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
        }
    }
}
