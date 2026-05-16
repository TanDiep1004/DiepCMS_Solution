/*
 *Sinh Viên : Nguyễn Tấn Điệp
 *MSV : 2123110145
 *Lớp : CCQ2311E
 *Ngày tạo : 16-05-2026
 *Mô tả : Thực thể khách hàng
 */
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Data.Entities
{
    public class Customer
    {
        // Khóa chính
        [Key]
        public int Id { get; set; }

        // Họ và tên, bắt buộc nhập
        [Required]
        public string FullName { get; set; }

        // Email, bắt buộc và đúng định dạng
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        // Số điện thoại
        public string? Phone { get; set; }

        // Địa chỉ
        public string? Address { get; set; }

        // Mật khẩu, bắt buộc nhập
        [Required]
        public string Password { get; set; }

        // Một khách hàng có nhiều đơn hàng
        public virtual ICollection<Order>? Orders { get; set; }
    }
}
