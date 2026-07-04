using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using CMS.Data.Entities; // Nháº­n diá»‡n thá»±c thá»ƒ User
using CMS.Data;          // ÄÃ£ thÃªm Ä‘á»ƒ há»‡ thá»‘ng hiá»ƒu ApplicationDbContext

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        // ÄÃ£ Ä‘á»“ng bá»™ sang ApplicationDbContext theo Ä‘Ãºng dá»± Ã¡n cá»§a báº¡n
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. DANH SÃCH THÃ€NH VIÃŠN
        public IActionResult Index()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        // 2. Táº O Má»šI USER (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 3. Táº O Má»šI USER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User model)
        {
            var checkExist = _context.Users.Any(u => u.Username == model.Username);
            if (checkExist)
            {
                ModelState.AddModelError("Username", "TÃªn Ä‘Äƒng nháº­p nÃ y Ä‘Ã£ tá»“n táº¡i trÃªn há»‡ thá»‘ng!");
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.PasswordHash))
            {
                model.PasswordHash = HashPassword(model.PasswordHash);
            }

            _context.Users.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // 4. Sá»¬A THÃ”NG TIN USER (GET)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // 5. Sá»¬A THÃ”NG TIN USER (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(User model, string NewPassword)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Id == model.Id);
            if (existingUser == null) return NotFound();

            // Cáº­p nháº­t cÃ¡c trÆ°á»ng cáº§n thiáº¿t
            existingUser.FullName = model.FullName;
            existingUser.Role = model.Role;

            if (!string.IsNullOrEmpty(NewPassword))
            {
                existingUser.PasswordHash = HashPassword(NewPassword); 
            }

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        // 6. XÃ“A USER
        public IActionResult Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // â”€â”€ HELPER: Hash password SHA256 â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash  = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLower();
        }
    }
}
