using System.ComponentModel.DataAnnotations;

namespace Services.DTOs
{
    public class WarrantyDto
    {
        public int Id { get; set; }
        public int PurchaseItemId { get; set; }
        public DateTime StartDate { get; set; }
        public int DurationMonths { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime EndDate { get; set; }
    }

    public class CreateWarrantyDto
    {
        [Required]
        public int PurchaseItemId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        [Range(1, 120)]
        public int DurationMonths { get; set; }

        [Required]
        [RegularExpression("^(active|expired|claimed)$")]
        public string Status { get; set; } = "active";
    }

    public class UpdateWarrantyDto
    {
        [Range(1, 120)]
        public int? DurationMonths { get; set; }

        [RegularExpression("^(active|expired|claimed)$")]
        public string? Status { get; set; }
    }
}