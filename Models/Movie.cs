using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission06_Fisher.Models
{
    public class Movie
    {
        [Key]
        public int MovieId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [MaxLength(200)]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year is required")]
        [Range(1888, 9999, ErrorMessage = "Year must be 1888 or later (the year the first movie came out)")]
        [Display(Name = "Year")]
        public int Year { get; set; }

        [MaxLength(200)]
        [Display(Name = "Director")]
        public string? Director { get; set; }

        // Foreign key to Category (normalization)
        [Display(Name = "Category")]
        public int? CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        [MaxLength(10)]
        [Display(Name = "Rating")]
        public string? Rating { get; set; }

        // Required fields per assignment
        [Required(ErrorMessage = "Edited status is required")]
        [Display(Name = "Edited")]
        public bool Edited { get; set; }

        [Required(ErrorMessage = "Copied to Plex status is required")]
        [Display(Name = "Copied to Plex")]
        public bool CopiedToPlex { get; set; }

        // Optional fields
        [MaxLength(100)]
        [Display(Name = "Lent To")]
        public string? LentTo { get; set; }

        [MaxLength(25)]
        [Display(Name = "Notes")]
        [StringLength(25, ErrorMessage = "Notes cannot exceed 25 characters.")]
        public string? Notes { get; set; }
    }
}
