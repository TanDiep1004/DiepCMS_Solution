using System.Collections.Generic;

namespace CMS.Data.Entities
{
    public class Category
    {
        public int Id { get; set; }

        // Thêm = null! để fix dòng 9
        public string Name { get; set; } = null!;

        // Thêm dấu ? để fix dòng 11 (Mô tả có thể để trống)
        public string? Description { get; set; }

        // Khởi tạo List mới để fix dòng 16
        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}