/*
 *Sinh Viên : Nguyễn Tấn Điệp
 *MSV : 2123110145
 *Lớp : CCQ2311E
 *Ngày tạo : 16-05-2026
 *Mô tả : Thực thể Sản phẩm 
 */

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CMS.Data.Entities
{
    public class Product
    {
        // Khóa chính
        [Key]
        public int Id { get; set; }

        // Tên sản phẩm, bắt buộc nhập
        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        public string Name { get; set; }

        // Mô tả sản phẩm
        public string? Description { get; set; }

        // Giá sản phẩm
        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Số lượng tồn kho
        public int StockQuantity { get; set; }

        // Hình ảnh sản phẩm
        public string? ImageUrl { get; set; }

        // Khóa ngoại danh mục sản phẩm
        public int CategoryProductId { get; set; }

        // Liên kết với bảng CategoryProduct
        [ForeignKey("CategoryProductId")]
        public virtual CategoryProduct? CategoryProduct { get; set; }
    }
}
