using System;

namespace CMS.Data.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;

        // Đảm bảo chính xác tên thuộc tính này để Controller hết lỗi
        public string PasswordHash { get; set; } = null!;

        public string FullName { get; set; } = null!;

        // Đảm bảo chính xác thuộc tính này để View (.cshtml) hết lỗi
        public string Role { get; set; } = null!;
    }
}