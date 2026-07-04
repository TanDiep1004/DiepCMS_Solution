using System.IO;
using CMS.Data;
using CMS.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace CMS.Backend.Controllers
{
    // ============================================================
    // API XÁC THỰC - Đăng ký / Đăng nhập cho React Frontend
    // ============================================================
    [ApiController]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly CMS.Backend.Services.IEmailService _emailService;

        public AuthApiController(ApplicationDbContext context, CMS.Backend.Services.IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // ── ĐĂNG KÝ ─────────────────────────────────────────────
        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password) || string.IsNullOrWhiteSpace(req.Email))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tên đăng nhập, email và mật khẩu." });

            if (req.Password.Length < 6)
                return BadRequest(new { message = "Mật khẩu phải có ít nhất 6 ký tự." });

            // Kiểm tra username đã tồn tại chưa
            var exists = await _context.Users.AnyAsync(u => u.Username == req.Username);
            if (exists)
                return Conflict(new { message = "Tên đăng nhập đã tồn tại, vui lòng chọn tên khác." });

            // Hash mật khẩu bằng SHA256
            var passwordHash = HashPassword(req.Password);

            // 1. Tạo tài khoản đăng nhập (User)
            var user = new User
            {
                Username     = req.Username.Trim(),
                FullName     = string.IsNullOrWhiteSpace(req.FullName) ? req.Username.Trim() : req.FullName.Trim(),
                PasswordHash = passwordHash,
                Role         = "Customer"   // Mặc định vai trò khách hàng
            };
            _context.Users.Add(user);

            // 2. Tạo bản ghi Khách hàng (Customer) để lưu Email và dùng cho giỏ hàng / quên mật khẩu
            var customer = new Customer
            {
                FullName = string.IsNullOrWhiteSpace(req.FullName) ? req.Username.Trim() : req.FullName.Trim(),
                Email    = req.Email.Trim(),
                Password = passwordHash
            };
            _context.Customers.Add(customer);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Đăng ký thành công!",
                user = new { user.Id, user.Username, user.FullName, user.Role, email = customer.Email }
            });
        }

        // ── ĐĂNG NHẬP ───────────────────────────────────────────
        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest(new { message = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu." });

            var passwordHash = HashPassword(req.Password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == req.Username && u.PasswordHash == passwordHash);

            if (user == null)
                return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng." });

            return Ok(new
            {
                message = "Đăng nhập thành công!",
                user = new { user.Id, user.Username, user.FullName, user.Role }
            });
        }

        // ── QUÊN MẬT KHẨU ────────────────────────────────────────
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest req)
        {
            if (string.IsNullOrWhiteSpace(req.Email))
                return BadRequest(new { message = "Vui lòng nhập Email." });

            // Lưu ý: Tìm khách hàng trong bảng Customers
            var customer = await _context.Customers.FirstOrDefaultAsync(c => c.Email == req.Email.Trim());
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng với email này trên hệ thống." });

            var tempPassword = Path.GetRandomFileName().Substring(0, 8);
            
            // LƯU Ý: Phải đồng bộ hàm HashPassword có Salt giống hệt hệ thống
            using var sha256 = SHA256.Create();
            var saltedPassword = tempPassword + "DiepCMS_Salt_2026_Secure_Key";
            var bytes = Encoding.UTF8.GetBytes(saltedPassword);
            var hash = sha256.ComputeHash(bytes);
            customer.Password = Convert.ToHexString(hash).ToLower();

            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();

            var emailBody = $@"
                <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e5e7eb; border-radius: 8px;'>
                    <h2 style='color: #1a56db;'>Yêu cầu khôi phục mật khẩu</h2>
                    <p>Xin chào <strong>{customer.FullName}</strong>,</p>
                    <p>Hệ thống đã tạo một mật khẩu tạm thời cho tài khoản của bạn:</p>
                    <p style='background-color: #f3f4f6; padding: 12px; font-size: 16px;'>
                        Mật khẩu tạm thời: <strong style='color: #d11a2a;'>{tempPassword}</strong>
                    </p>
                    <p>Vui lòng đăng nhập bằng mật khẩu này và đổi lại mật khẩu mới ngay!</p>
                </div>";

            try
            {
                _ = _emailService.SendEmailAsync(customer.Email, "Khôi phục mật khẩu tài khoản - DiepCMS", emailBody);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi gửi email quên mật khẩu: " + ex.Message);
            }

            return Ok(new { message = "Mật khẩu khôi phục tạm thời đã được gửi thành công đến email của bạn!" });
        }

        // ── HELPER: Hash password SHA256 ─────────────────────────
        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash  = sha256.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLower();
        }
    }

    // ── DTO Models ───────────────────────────────────────────────
    public class RegisterRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class ForgotPasswordRequest
    {
        public string Email { get; set; } = string.Empty;
    }
}
