using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.Models
{
    public class Book
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? Author { get; set; }
        
        [MaxLength(20)]
        public string? ISBN { get; set; }
        
        public int? PublishedYear { get; set; }
        
        public decimal Price { get; set; }
        
        [Required]
        public int CategoryId { get; set; }
        
        public bool IsPublic { get; set; } = true; // Sách công khai
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Navigation property
        public Category Category { get; set; } = null!;
    }
}

