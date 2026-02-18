using System.ComponentModel.DataAnnotations;

namespace Mission06_Nielson.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required]
        public string CategoryName { get; set; } = string.Empty; 
    }
}