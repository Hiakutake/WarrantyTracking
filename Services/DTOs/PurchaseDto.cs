using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class PurchaseDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public int StoreId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public List<PurchaseItemDto> Items { get; set; } = new();
    }

    public class CreatePurchaseDto
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public int StoreId { get; set; }

        [Required]
        public DateTime PurchaseDate { get; set; }

        [Required]
        [StringLength(50)]
        public string OrderNumber { get; set; } = string.Empty;

        [Required]
        [MinLength(1)]
        public List<CreatePurchaseItemDto> Items { get; set; } = new();
    }
}