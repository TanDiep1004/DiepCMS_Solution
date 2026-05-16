/*
    *Sinh Viên : Nguyễn Tấn Điệp
    *MSV : 2123110145
    *Lớp : CCQ2311E
    *Ngày tạo : 16-05-2026
    *Mô tả : Thực thể Người dùng 
    */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Data.Entities
{
    public class User
    {
        // Khóa chính
        public int Id { get; set; }

        // Tên đăng nhập
        public string Username { get; set; }

        // Mật khẩu đã mã hóa
        public string PasswordHash { get; set; }

        // Họ và tên người dùng
        public string FullName { get; set; }

        // Vai trò người dùng
        // Ví dụ: Quản trị viên, Biên tập viên
        public string Role { get; set; }
    }
}
