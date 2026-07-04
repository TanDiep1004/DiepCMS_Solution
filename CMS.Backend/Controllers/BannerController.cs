using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMS.Data;
using CMS.Data.Entities;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class BannerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BannerController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // DANH SÁCH BANNER
        public async Task<IActionResult> Index()
        {
            var banners = await _context.Banners.OrderBy(b => b.SortOrder).ToListAsync();
            return View(banners);
        }

        // THÊM BANNER (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // THÊM BANNER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Banner model, IFormFile? imageFile)
        {
            ModelState.Remove("ImageUrl");
            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    model.ImageUrl = await SaveImageAsync(imageFile);
                }
                model.CreatedDate = DateTime.Now;
                _context.Banners.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // SỬA BANNER (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return NotFound();
            return View(banner);
        }

        // SỬA BANNER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Banner model, IFormFile? imageFile)
        {
            if (id != model.Id) return BadRequest();
            ModelState.Remove("ImageUrl");

            if (ModelState.IsValid)
            {
                var existing = await _context.Banners.FindAsync(id);
                if (existing == null) return NotFound();

                existing.Title = model.Title;
                existing.Description = model.Description;
                existing.LinkUrl = model.LinkUrl;
                existing.SortOrder = model.SortOrder;
                existing.IsActive = model.IsActive;

                if (imageFile != null && imageFile.Length > 0)
                {
                    DeleteOldImage(existing.ImageUrl);
                    existing.ImageUrl = await SaveImageAsync(imageFile);
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        // XÓA BANNER
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner != null)
            {
                DeleteOldImage(banner.ImageUrl);
                _context.Banners.Remove(banner);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // HELPER: Lưu ảnh
        private async Task<string?> SaveImageAsync(IFormFile file)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext)) return null;
            if (file.Length > 5 * 1024 * 1024) return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "banners");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{ext}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            return "/uploads/banners/" + uniqueFileName;
        }

        // HELPER: Xóa ảnh cũ
        private void DeleteOldImage(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl)) return;
            if (!imageUrl.StartsWith("/uploads/")) return;
            var oldFilePath = Path.Combine(_env.WebRootPath, imageUrl.TrimStart('/'));
            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
        }
    }
}
