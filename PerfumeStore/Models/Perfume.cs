using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PerfumeStore.Models
{
    public class Perfume
    {
        [Key]
        public int PerfumeID { get; set; }

        [Required(ErrorMessage = "Brand is required")]
        [Column(TypeName = "nvarchar(60)")]
        public string Brand { get; set; } = string.Empty;

        [Required(ErrorMessage = "Perfume name is required")]
        [Display(Name = "Perfume Name")]
        [Column(TypeName = "nvarchar(100)")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        [Column(TypeName = "nvarchar(20)")]
        public string Category { get; set; } = "Unisex";

        [Range(10, 500, ErrorMessage = "Size must be between 10 and 500 ml")]
        [Display(Name = "Size (ml)")]
        public int SizeMl { get; set; } = 100;

        [Range(1, 10000000, ErrorMessage = "Price must be greater than 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [StringLength(500)]
        [Column(TypeName = "nvarchar(500)")]
        public string? Description { get; set; }

        [Column(TypeName = "nvarchar(300)")]
        public string? ImagePath { get; set; }
    }
}
