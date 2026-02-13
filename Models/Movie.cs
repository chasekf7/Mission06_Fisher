using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Fisher.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        [MaxLength(200)]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        [Display(Name = "Year")]
        public string Year { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Display(Name = "Director")]
        public string Director { get; set; } = string.Empty;

        // Foreign key to Category (normalization)
        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [Required]
        [MaxLength(10)]
        [Display(Name = "Rating")]
        public string Rating { get; set; } = string.Empty;

        // Optional fields
        [Display(Name = "Edited")]
        public bool? Edited { get; set; }

        [MaxLength(100)]
        [Display(Name = "Lent To")]
        public string? LentTo { get; set; }

        [MaxLength(25)]
        [Display(Name = "Notes")]
        [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
        public string? Notes { get; set; }
    }
}
