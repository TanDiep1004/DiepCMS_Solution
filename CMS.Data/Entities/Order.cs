using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations.Schema;


namespace CMS.Data.Entities

{

    public class Order

    {

        [Key]

        public int Id { get; set; }




        public int CustomerId { get; set; }


        public int Status { get; set; } // 0: Chờ duyệt, 1: Đang giao, 2: Đã xong

        public string? Notes { get; set; }

        [StringLength(50)]
        public string? PaymentMethod { get; set; } // "COD" or "BankTransfer"

        public int PaymentStatus { get; set; } // 0: Chưa thanh toán, 1: Đã thanh toán


        [ForeignKey("CustomerId")]

        public virtual Customer? Customer { get; set; }


        public virtual ICollection<OrderDetail>? OrderDetails { get; set; }

    }

}