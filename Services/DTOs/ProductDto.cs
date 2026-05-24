using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Model { get; set; }
        public string? Category { get; set; }
        public int ManufacturerId { get; set; }
    }

    public class CreateProductDto
    {
        [Required(ErrorMessage = "Название обязательно")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Model { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        [Required]
        public int ManufacturerId { get; set; }
    }
}