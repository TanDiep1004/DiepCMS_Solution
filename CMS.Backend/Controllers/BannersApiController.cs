using CMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMS.Backend.Controllers
{
    [ApiController]
    [Route("api/banners")]
    public class BannersApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BannersApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/banners - lấy tất cả banner đang Active
        [HttpGet]
        public async Task<IActionResult> GetBanners()
        {
            var banners = await _context.Banners
                .Where(b => b.IsActive)
                .OrderBy(b => b.SortOrder)
                .Select(b => new {
                    b.Id,
                    b.Title,
                    b.Description,
                    b.ImageUrl,
                    b.LinkUrl,
                    b.SortOrder
                })
                .ToListAsync();

            return Ok(banners);
        }
    }
}
