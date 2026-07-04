namespace CMS.Data.Entities
{

    public class Post
    {

        public int Id { get; set; }

        public string Title { get; set; } // Tiêu đề bài viết

        public string Content { get; set; } // Nội dung chi tiết

        public string ImageUrl { get; set; } // Hình ảnh đại diện

        public DateTime CreatedDate { get; set; } = DateTime.Now;


        // Khóa ngoại liên kết tới Category

        public int CategoryId { get; set; }

        public virtual Category Category { get; set; }

    }

}