using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.DTOs
{
    // DTO để trả về (GET)
    public class BookDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? ISBN { get; set; }
        public int? PublishedYear { get; set; }
        public decimal Price { get; set; }
        public bool IsPublic { get; set; }
        public string CategoryName { get; set; } = string.Empty; // Chỉ lấy tên
        public DateTime CreatedAt { get; set; }
    }
    
    // DTO để nhận vào (POST/PUT)
    public class BookCreateDto
    {
        [Required(ErrorMessage = "Tên sách là bắt buộc")]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? Author { get; set; }
        
        [MaxLength(20)]
        public string? ISBN { get; set; }
        
        [Range(1000, 2100, ErrorMessage = "Năm xuất bản không hợp lệ")]
        public int? PublishedYear { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải >= 0")]
        public decimal Price { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        public bool IsPublic { get; set; } = true;
    }
}

