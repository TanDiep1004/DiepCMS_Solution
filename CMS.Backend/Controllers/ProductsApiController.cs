using CMS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CMS.Backend.Controllers
{
    // ============================================================
    // API SẢN PHẨM - dùng cho React Frontend
    // ============================================================
    [ApiController]
    [Route("api/products")]
    public class ProductsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/products  - lấy tất cả sản phẩm kèm danh mục (Hỗ trợ lọc & phân trang)
        [HttpGet]
        public async Task<IActionResult> GetProducts(
            [FromQuery] string? search,
            [FromQuery] int? categoryId,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                // 1. Bắt đầu với IQueryable
                var query = _context.Products
                    .Include(p => p.CategoryProduct)
                    .AsQueryable();

                // 2. Áp dụng các bộ lọc (Filtering)
                if (!string.IsNullOrWhiteSpace(search))
                {
                    query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));
                }

                if (categoryId.HasValue && categoryId.Value > 0)
                {
                    query = query.Where(p => p.CategoryProductId == categoryId.Value);
                }

                if (minPrice.HasValue)
                {
                    query = query.Where(p => p.Price >= minPrice.Value);
                }

                if (maxPrice.HasValue)
                {
                    query = query.Where(p => p.Price <= maxPrice.Value);
                }

                // Đếm tổng số bản ghi trước khi phân trang (dùng để làm giao diện phân trang)
                int totalCount = await query.CountAsync();

                // 3. Áp dụng phân trang (Pagination)
                var products = await query
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new {
                        p.Id,
                        p.Name,
                        p.Description,
                        p.Price,
                        p.StockQuantity,
                        p.ImageUrl,
                        p.CategoryProductId,
                        CategoryName = p.CategoryProduct != null ? p.CategoryProduct.Name : null
                    })
                    .ToListAsync();

                // 4. Trả về kết quả
                return Ok(new 
                { 
                    totalCount = totalCount, 
                    page = page, 
                    pageSize = pageSize, 
                    data = products 
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách sản phẩm", error = ex.Message });
            }
        }

        // GET: api/products/categories - lấy danh mục sản phẩm
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _context.CategoriesProducts
                    .Select(c => new { c.Id, c.Name })
                    .ToListAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh mục", error = ex.Message });
            }
        }
    }

    // ============================================================
    // API BÀI VIẾT / TIN TỨC - dùng cho React Frontend
    // ============================================================
    [ApiController]
    [Route("api/posts")]
    public class PostsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PostsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/posts  - lấy tất cả bài viết kèm chuyên mục
        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            try
            {
                var posts = await _context.Posts
                    .Include(p => p.Category)
                    .OrderByDescending(p => p.Id)
                    .Select(p => new {
                        p.Id,
                        p.Title,
                        p.Content,
                        p.ImageUrl,
                        p.CreatedDate,
                        p.CategoryId,
                        CategoryName = p.Category != null ? p.Category.Name : null
                    })
                    .ToListAsync();
                return Ok(posts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh sách bài viết", error = ex.Message });
            }
        }
        // GET: api/posts/categories - lấy danh mục bài viết
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            try
            {
                var categories = await _context.Categories
                    .Select(c => new { c.Id, c.Name })
                    .ToListAsync();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi khi lấy danh mục bài viết", error = ex.Message });
            }
        }
    }
}
