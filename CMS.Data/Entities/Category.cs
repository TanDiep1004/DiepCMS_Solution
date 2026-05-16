    /*
    *Sinh Viên : Nguyễn Tấn Điệp
    *MSV : 2123110145
    *Lớp : CCQ2311E
    *Ngày tạo : 16-05-2026
    *Mô tả : thực thể bài viết trên website
    */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Data.Entities
{
    public class Category
    {
        // Mã danh mục
        public int Id { get; set; }

        // Tên danh mục
        public string Name { get; set; }

        // Mô tả danh mục
        public string Description { get; set; }

        // Khóa ngoại danh mục
        public int CategoryId { get; set; }

        // Một danh mục có nhiều bài viết
        public virtual ICollection<Post> Posts { get; set; }
    }
}
