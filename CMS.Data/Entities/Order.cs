/*
 *Sinh Viên : Nguyễn Tấn Điệp
 *MSV : 2123110145
 *Lớp : CCQ2311E
 *Ngày tạo : 16-05-2026
 *Mô tả : Thực thể Đơn hàng 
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
     public  class Order
    {
        // Khóa chính
        [Key]
        public int Id { get; set; }

        // Ngày đặt hàng
        public DateTime OrderDate { get; set; } = DateTime.Now;

        // Khóa ngoại khách hàng
        public int CustomerId { get; set; }

        // Trạng thái đơn hàng
        // 0: Chờ duyệt, 1: Đang giao, 2: Đã xong
        public int Status { get; set; }

        // Ghi chú đơn hàng
        public string? Notes { get; set; }

        // Liên kết với bảng Customer
        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }

        // Một đơn hàng có nhiều chi tiết đơn hàng
        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
