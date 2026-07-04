using CMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin,Editor")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Khi báº¡n gÃµ /Admin, nÃ³ sáº½ gá»i hÃ m nÃ y
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalPosts = await _context.Posts.CountAsync();
            ViewBag.TotalCustomers = await _context.Customers.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalOrders = await _context.Orders.CountAsync();

            return View(); // NÃ³ sáº½ tÃ¬m file /Views/Admin/Index.cshtml
        }
    }
}
