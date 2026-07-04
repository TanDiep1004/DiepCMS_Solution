using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering; // Cáº§n thiáº¿t Ä‘á»ƒ dÃ¹ng SelectList
using Microsoft.EntityFrameworkCore;
using CMS.Data;
using CMS.Data.Entities;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class PostController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PostController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // TRANG DANH SÃCH BÃ€I VIáº¾T
        public async Task<IActionResult> Index()
        {
            var posts = await _context.Posts.Include(p => p.Category).ToListAsync();
            return View(posts);
        }

        // Má»ž FORM VIáº¾T BÃ€I Má»šI (GET) - ÄÃƒ ÄIá»€N DATA CHUYÃŠN Má»¤C
        [HttpGet]
        public IActionResult Create()
        {
            // Äiá»n dá»¯ liá»‡u vÃ o ViewBag Ä‘á»ƒ form hiá»ƒn thá»‹ Ä‘Æ°á»£c danh sÃ¡ch chuyÃªn má»¥c
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // Xá»¬ LÃ LÆ¯U BÃ€I VIáº¾T Má»šI (POST) - ÄÃƒ Xá»¬ LÃ Lá»–I IMAGE NULL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Content,CategoryId")] Post post, IFormFile? uploadImage)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                // Xá»­ lÃ½ upload áº£nh náº¿u ngÆ°á»i dÃ¹ng cÃ³ chá»n file
                if (uploadImage != null && uploadImage.Length > 0)
                {
                    var savedPath = await SaveImageAsync(uploadImage);
                    if (savedPath != null)
                    {
                        post.ImageUrl = savedPath;
                    }
                    else
                    {
                        post.ImageUrl = string.Empty;
                    }
                }
                else
                {
                    post.ImageUrl = string.Empty;
                }

                _context.Add(post);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Náº¿u lá»—i, pháº£i náº¡p láº¡i danh sÃ¡ch chuyÃªn má»¥c Ä‘á»ƒ form khÃ´ng bá»‹ máº¥t
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", post.CategoryId);
            return View(post);
        }

        // Má»ž FORM CHá»ˆNH Sá»¬A BÃ€I VIáº¾T (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();

            // Náº¡p danh sÃ¡ch chuyÃªn má»¥c cho dropdown
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", post.CategoryId);
            return View(post);
        }

        // Xá»¬ LÃ LÆ¯U Cáº¬P NHáº¬T BÃ€I VIáº¾T (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content,ImageUrl,CategoryId")] Post post, IFormFile? uploadImage)
        {
            if (id != post.Id) return NotFound();

            ModelState.Remove("Category");

            if (ModelState.IsValid)
            {
                // Náº¿u ngÆ°á»i dÃ¹ng chá»n file áº£nh má»›i â†’ upload vÃ  cáº­p nháº­t Ä‘Æ°á»ng dáº«n
                if (uploadImage != null && uploadImage.Length > 0)
                {
                    var savedPath = await SaveImageAsync(uploadImage);
                    if (savedPath != null)
                    {
                        // XÃ³a áº£nh cÅ© trong thÆ° má»¥c uploads (náº¿u lÃ  file local, khÃ´ng pháº£i URL ngoÃ i)
                        DeleteOldImage(post.ImageUrl);
                        post.ImageUrl = savedPath;
                    }
                }

                if (string.IsNullOrEmpty(post.ImageUrl))
                {
                    post.ImageUrl = string.Empty;
                }

                try
                {
                    _context.Update(post);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Posts.Any(e => e.Id == post.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.CategoryList = new SelectList(_context.Categories, "Id", "Name", post.CategoryId);
            return View(post);
        }

        // Xá»¬ LÃ XÃ“A BÃ€I VIáº¾T
        public async Task<IActionResult> Delete(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post != null)
            {
                DeleteOldImage(post.ImageUrl);
                _context.Posts.Remove(post);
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
                try
                {
                    System.IO.File.Delete(oldFilePath);
                }
                catch { }
            }
        }
    }
}
