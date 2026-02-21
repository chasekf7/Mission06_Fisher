using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Mission06_Fisher.Models
{
    /// <summary>
    /// View model used to pass the Movie form data along with
    /// dropdown lists for Category and Rating.
    /// </summary>
    public class MovieViewModel
    {
        public Movie Movie { get; set; } = new Movie();

        public IEnumerable<SelectListItem> Categories { get; set; } = new List<SelectListItem>();

        // Rating options as specified in the assignment (G, PG, PG-13, R)
        public IEnumerable<SelectListItem> Ratings { get; set; } = new List<SelectListItem>
        {
            new SelectListItem { Value = "G",     Text = "G" },
            new SelectListItem { Value = "PG",    Text = "PG" },
            new SelectListItem { Value = "PG-13", Text = "PG-13" },
            new SelectListItem { Value = "R",     Text = "R" }
        };
    }
}
