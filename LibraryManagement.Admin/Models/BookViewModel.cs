using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Admin.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Tên sách là bắt buộc")]
        [Display(Name = "Tên sách")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Display(Name = "Tác giả")]
        [MaxLength(100)]
        public string? Author { get; set; }
        
        [Display(Name = "ISBN")]
        [MaxLength(20)]
        public string? ISBN { get; set; }
        
        [Display(Name = "Năm xuất bản")]
        [Range(1000, 2100)]
        public int? PublishedYear { get; set; }
        
        [Display(Name = "Giá")]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [Required]
        [Display(Name = "Thể loại")]
        public int CategoryId { get; set; }
        
        [Display(Name = "Công khai")]
        public bool IsPublic { get; set; } = true;
        
        // Chỉ dùng để hiển thị
        public string? CategoryName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}