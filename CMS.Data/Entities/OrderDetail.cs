/*
 *Sinh Viên : Nguyễn Tấn Điệp
 *MSV : 2123110145
 *Lớp : CCQ2311E
 *Ngày tạo : 16-05-2026
 *Mô tả : Thực thể Chi tiết đơn hàng  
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
    public class OrderDetail
    {
        // Khóa chính
        [Key]
        public int Id { get; set; }

        // Khóa ngoại đơn hàng
        public int OrderId { get; set; }

        // Khóa ngoại sản phẩm
        public int ProductId { get; set; }

        // Số lượng sản phẩm
        public int Quantity { get; set; }

        // Giá sản phẩm tại thời điểm mua
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        // Liên kết với bảng Order
        [ForeignKey("OrderId")]
        public virtual Order? Order { get; set; }

        // Liên kết với bảng Product
        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }
    }
}
