using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mission06_Fisher.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
