using CMS.Data;
using CMS.Data.Entities;
using CMS.Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

namespace CMS.Backend.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public OrdersApiController(ApplicationDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("checkout")]
        public async Task<IActionResult> Checkout([FromBody] CheckoutRequest req)
        {
            if (req == null || req.Items == null || req.Items.Count == 0)
            {
                return BadRequest(new { message = "Giỏ hàng không có sản phẩm." });
            }

            if (string.IsNullOrWhiteSpace(req.FullName) || string.IsNullOrWhiteSpace(req.Phone) || string.IsNullOrWhiteSpace(req.Address))
            {
                return BadRequest(new { message = "Vui lòng nhập đầy đủ họ tên, số điện thoại và địa chỉ giao hàng." });
            }

            // 1. Tìm hoặc tạo Customer phù hợp trong bảng Customers
            var email = $"{req.Username ?? "user"}@DiepCMS.net";
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Phone == req.Phone);
            if (customer == null)
            {
                customer = new Customer
                {
                    FullName = req.FullName.Trim(),
                    Email = email,
                    Phone = req.Phone.Trim(),
                    Address = req.Address.Trim(),
                    Password = "123" // Giá trị mặc định
                };
                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();
            }
            else
            {
                customer.FullName = req.FullName.Trim();
                customer.Address = req.Address.Trim();
                _context.Customers.Update(customer);
                await _context.SaveChangesAsync();
            }

            // 2. Tạo đơn hàng mới
            var order = new Order
            {
                CustomerId = customer.Id,
                Status = 0, // Chờ duyệt
                Notes = req.Notes,
                PaymentMethod = req.PaymentMethod,
                PaymentStatus = 0 // 0: Chưa thanh toán
            };
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // 3. Tạo chi tiết đơn hàng
            foreach (var item in req.Items)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.Id,
                        ProductId = product.Id,
                        Quantity = item.Quantity,
                        UnitPrice = (decimal)product.Price
                    };
                    _context.OrderDetails.Add(orderDetail);

                    // Trừ số lượng tồn kho nếu còn hàng
                    if (product.StockQuantity >= item.Quantity)
                    {
                        product.StockQuantity -= item.Quantity;
                    }
                    _context.Products.Update(product);
                }
            }
            await _context.SaveChangesAsync();

            // 4. Gửi email xác nhận đơn hàng
            if (!string.IsNullOrEmpty(customer.Email))
            {
                var orderDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                var paymentMethodText = req.PaymentMethod == "BankTransfer" ? "Chuyển khoản qua ngân hàng" : "Thanh toán khi nhận hàng (COD)";
                
                var htmlContent = $@"
                <div style='font-family: ""Segoe UI"", Tahoma, Geneva, Verdana, sans-serif; line-height: 1.6; max-width: 650px; margin: 0 auto; border: 1px solid #e5e7eb; border-radius: 12px; overflow: hidden; background-color: #ffffff; box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);'>
                    <div style='background: linear-gradient(135deg, #1e3a8a 0%, #3b82f6 100%); color: #ffffff; padding: 25px 20px; text-align: center;'>
                        <h1 style='margin: 0; font-size: 24px; font-weight: 600; letter-spacing: 0.5px;'>XÁC NHẬN ĐƠN HÀNG</h1>
                        <p style='margin: 8px 0 0 0; font-size: 14px; opacity: 0.9;'>Mã đơn hàng: <strong style='font-size: 16px; background-color: rgba(255,255,255,0.2); padding: 2px 8px; border-radius: 4px;'>#{order.Id}</strong></p>
                    </div>
                    
                    <div style='padding: 30px;'>
                        <p style='font-size: 16px; color: #374151;'>Kính chào <strong>{customer.FullName}</strong>,</p>
                        <p style='font-size: 15px; color: #4b5563;'>Cảm ơn bạn đã tin tưởng mua sắm tại <strong>DiepCMS Fashion</strong>. Hệ thống đã tiếp nhận đơn hàng của bạn vào lúc <strong>{orderDate}</strong>.</p>
                        
                        <div style='background-color: #f8fafc; border-left: 4px solid #3b82f6; padding: 16px 20px; margin: 25px 0; border-radius: 0 8px 8px 0;'>
                            <h3 style='margin: 0 0 12px 0; color: #1e293b; font-size: 16px;'>Thông Tin Giao Hàng & Thanh Toán</h3>
                            <table style='width: 100%; font-size: 14px; color: #475569;'>
                                <tr><td style='padding: 4px 0; width: 130px;'><strong>Khách hàng:</strong></td><td style='padding: 4px 0; color: #0f172a;'>{customer.FullName}</td></tr>
                                <tr><td style='padding: 4px 0;'><strong>Điện thoại:</strong></td><td style='padding: 4px 0; color: #0f172a;'>{customer.Phone}</td></tr>
                                <tr><td style='padding: 4px 0;'><strong>Địa chỉ:</strong></td><td style='padding: 4px 0; color: #0f172a;'>{customer.Address}</td></tr>
                                <tr><td style='padding: 4px 0;'><strong>Thời gian đặt:</strong></td><td style='padding: 4px 0; color: #0f172a;'>{orderDate}</td></tr>
                                <tr><td style='padding: 4px 0;'><strong>Thanh toán:</strong></td><td style='padding: 4px 0; color: #0f172a;'>{paymentMethodText}</td></tr>
                                {(string.IsNullOrEmpty(req.Notes) ? "" : $"<tr><td style='padding: 4px 0;'><strong>Ghi chú:</strong></td><td style='padding: 4px 0; color: #0f172a;'><em>{req.Notes}</em></td></tr>")}
                            </table>
                        </div>

                        <h3 style='color: #1e293b; font-size: 16px; margin-bottom: 12px; border-bottom: 2px solid #e2e8f0; padding-bottom: 8px;'>Chi Tiết Sản Phẩm</h3>
                        <table style='width: 100%; border-collapse: collapse; margin-bottom: 25px; font-size: 14px;'>
                            <thead>
                                <tr style='background-color: #f1f5f9; color: #475569;'>
                                    <th style='padding: 12px; text-align: left; border: 1px solid #e2e8f0; border-radius: 6px 0 0 0;'>Sản phẩm</th>
                                    <th style='padding: 12px; text-align: center; border: 1px solid #e2e8f0; width: 60px;'>SL</th>
                                    <th style='padding: 12px; text-align: right; border: 1px solid #e2e8f0; width: 100px;'>Đơn giá</th>
                                    <th style='padding: 12px; text-align: right; border: 1px solid #e2e8f0; border-radius: 0 6px 0 0; width: 110px;'>Thành tiền</th>
                                </tr>
                            </thead>
                            <tbody>";

                decimal totalAmount = 0;
                foreach (var item in req.Items)
                {
                    var p = await _context.Products.FindAsync(item.ProductId);
                    if (p != null)
                    {
                        var lineTotal = (decimal)p.Price * item.Quantity;
                        totalAmount += lineTotal;
                        htmlContent += $@"
                                <tr>
                                    <td style='padding: 12px; border: 1px solid #e2e8f0; color: #0f172a; font-weight: 500;'>{p.Name}</td>
                                    <td style='padding: 12px; border: 1px solid #e2e8f0; text-align: center; color: #475569;'>{item.Quantity}</td>
                                    <td style='padding: 12px; border: 1px solid #e2e8f0; text-align: right; color: #475569;'>{((decimal)p.Price).ToString("N0")}đ</td>
                                    <td style='padding: 12px; border: 1px solid #e2e8f0; text-align: right; color: #0f172a; font-weight: 600;'>{lineTotal.ToString("N0")}đ</td>
                                </tr>";
                    }
                }

                htmlContent += $@"
                            </tbody>
                            <tfoot>
                                <tr>
                                    <td colspan='3' style='padding: 14px 12px; text-align: right; font-weight: 600; color: #475569; border: 1px solid #e2e8f0; background-color: #f8fafc;'>Tổng tiền thanh toán:</td>
                                    <td style='padding: 14px 12px; text-align: right; font-weight: 700; color: #dc2626; font-size: 16px; border: 1px solid #e2e8f0; background-color: #f8fafc;'>{totalAmount.ToString("N0")}đ</td>
                                </tr>
                            </tfoot>
                        </table>
                        
                        <div style='text-align: center; margin-top: 30px; padding-top: 20px; border-top: 1px dashed #cbd5e1;'>
                            <p style='font-size: 14px; color: #64748b; margin-bottom: 8px;'>Chúng tôi sẽ sớm liên hệ với bạn để xác nhận giao hàng.</p>
                            <p style='font-size: 13px; color: #94a3b8;'>Cần hỗ trợ? Hãy phản hồi lại email này hoặc gọi Hotline: <strong style='color: #3b82f6;'>1900 1234</strong></p>
                        </div>
                    </div>
                </div>";

                try
                {
                    // Gửi email bất đồng bộ, không block luồng
                    _ = _emailService.SendEmailAsync(customer.Email, $"[DiepCMS] Đơn hàng #{order.Id} đã được đặt thành công", htmlContent);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi gửi email: " + ex.Message);
                }
            }

            return Ok(new { message = "Đặt hàng thành công!", orderId = order.Id });
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetHistory([FromQuery] string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return BadRequest(new { message = "Vui lòng cung cấp username." });
            }

            var email = $"{username}@DiepCMS.net";
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == email);
            if (customer == null)
            {
                return Ok(new List<object>()); // Chưa có đơn hàng nào
            }

            var orders = await _context.Orders
                .Include(o => o.OrderDetails)
                    .ThenInclude(d => d.Product)
                .Where(o => o.CustomerId == customer.Id)
                .OrderByDescending(o => o.Id)
                .Select(o => new {
                    o.Id,
                    o.Status,
                    o.PaymentMethod,
                    o.PaymentStatus,
                    o.Notes,
                    TotalAmount = o.OrderDetails.Sum(d => d.Quantity * d.UnitPrice),
                    Items = o.OrderDetails.Select(d => new {
                        ProductName = d.Product.Name,
                        ImageUrl = d.Product.ImageUrl,
                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice
                    })
                })
                .ToListAsync();

            return Ok(orders);
        }
    }

    public class CheckoutRequest
    {
        public string? Username { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public string? PaymentMethod { get; set; }
        public List<CartItemDto> Items { get; set; } = new();
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
