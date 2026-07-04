using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMS.Data;
using CMS.Data.Entities;

namespace CMS.Backend.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // HÀM DANH SÁCH: Đã bổ sung Include để nạp bảng Customer kèm theo đơn hàng
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .ToListAsync();

            return View(orders);
        }

        // HÀM HỦY ĐƠN HÀNG
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // HÀM THÊM ĐƠN HÀNG
        public IActionResult Create()
        {
            ViewBag.Customers = _context.Customers.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order model)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Customers = _context.Customers.ToList();
            return View(model);
        }

        // HÀM SỬA ĐƠN HÀNG
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            
            ViewBag.Customers = _context.Customers.ToList();
            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Order model)
        {
            if (id != model.Id) return BadRequest();

            if (ModelState.IsValid)
            {
                var existing = await _context.Orders.FindAsync(id);
                if (existing == null) return NotFound();

                existing.CustomerId = model.CustomerId;
                existing.Status = model.Status;
                existing.Notes = model.Notes;
                existing.PaymentMethod = model.PaymentMethod;
                existing.PaymentStatus = model.PaymentStatus;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Customers = _context.Customers.ToList();
            return View(model);
        }

        // HÀM XEM CHI TIẾT ĐƠN HÀNG
        public async Task<IActionResult> Details(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                    .ThenInclude(od => od.Product)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (order == null) return NotFound();
            return View(order);
        }

        // HÀM SỬA SỐ LƯỢNG SẢN PHẨM HOẶC XÓA (nếu = 0)
        [HttpPost]
        public async Task<IActionResult> UpdateDetailQuantity(int orderId, int detailId, int quantity)
        {
            var detail = await _context.OrderDetails.Include(d => d.Product).FirstOrDefaultAsync(d => d.Id == detailId && d.OrderId == orderId);
            if (detail != null)
            {
                if (quantity <= 0)
                {
                    // Trả lại kho
                    if (detail.Product != null) { detail.Product.StockQuantity += detail.Quantity; }
                    _context.OrderDetails.Remove(detail);
                }
                else
                {
                    if (detail.Product != null) {
                        // Trả lại kho số lượng cũ, trừ đi số lượng mới
                        detail.Product.StockQuantity += detail.Quantity;
                        detail.Product.StockQuantity -= quantity;
                    }
                    detail.Quantity = quantity;
                }
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = orderId });
        }

        // HÀM XÓA CHI TIẾT SẢN PHẨM TRONG ĐƠN HÀNG
        [HttpPost]
        public async Task<IActionResult> DeleteDetail(int orderId, int detailId)
        {
            var detail = await _context.OrderDetails.Include(d => d.Product).FirstOrDefaultAsync(d => d.Id == detailId && d.OrderId == orderId);
            if (detail != null)
            {
                // Trả lại kho khi hủy
                if (detail.Product != null) { detail.Product.StockQuantity += detail.Quantity; }
                _context.OrderDetails.Remove(detail);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        // HÀM XÓA 1 CÁI SẢN PHẨM (Giảm số lượng đi 1)
        [HttpPost]
        public async Task<IActionResult> RemoveOneItem(int orderId, int detailId)
        {
            var detail = await _context.OrderDetails.Include(d => d.Product).FirstOrDefaultAsync(d => d.Id == detailId && d.OrderId == orderId);
            if (detail != null)
            {
                // Trả lại kho 1 cái
                if (detail.Product != null) { detail.Product.StockQuantity += 1; }
                
                detail.Quantity -= 1;
                if (detail.Quantity <= 0)
                {
                    _context.OrderDetails.Remove(detail);
                }
                
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
    }
}
