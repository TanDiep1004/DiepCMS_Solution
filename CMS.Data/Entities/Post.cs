/*
 *Sinh Viên : Nguyễn Tấn Điệp
 *MSV : 2123110145
 *Lớp : CCQ2311E
 *Ngày tạo : 16-05-2026
 *Mô tả : Thực thể Bài viết 
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Data.Entities
{
    public class Post
    {
        // Khóa chính
        public int Id { get; set; }

        // Tiêu đề bài viết
        public string Title { get; set; }

        // Nội dung chi tiết
        public string Content { get; set; }

        // Hình ảnh đại diện
        public string ImageUrl { get; set; }

        // Ngày tạo bài viết
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // Khóa ngoại danh mục
        public int CategoryId { get; set; }

        // Liên kết với bảng Category
        public virtual Category Category { get; set; }
    }
}
