using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.DTOs
{
    // DTO để trả về (GET)
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
    
    // DTO để nhận vào (POST/PUT)
    public class CategoryCreateDto
    {
        [Required(ErrorMessage = "Tên thể loại là bắt buộc")]
        [MaxLength(100, ErrorMessage = "Tên không được quá 100 ký tự")]
        public string Name { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}

