using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Admin.Models
{
    public class CategoryViewModel
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Tên thể loại là bắt buộc")]
        [Display(Name = "Tên thể loại")]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Display(Name = "Mô tả")]
        [MaxLength(500)]
        public string? Description { get; set; }
    }
}