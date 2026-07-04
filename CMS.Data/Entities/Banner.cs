using System.ComponentModel.DataAnnotations;

namespace CMS.Data.Entities
{
    public class Banner
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        [StringLength(500)]
        public string? LinkUrl { get; set; }

        public int SortOrder { get; set; } // Thứ tự hiển thị

        public bool IsActive { get; set; } = true; // Bật/tắt hiển thị

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}
