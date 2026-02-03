using System.ComponentModel.DataAnnotations;

namespace Mission06_Nielson.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }
        public string Category { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public string Director { get; set; }
        public string Rating { get; set; }
        public string? Edited { get; set; }
        public string? LentTo { get; set; } = string.Empty;
        public string? Notes { get; set; } = string.Empty;

    }
}