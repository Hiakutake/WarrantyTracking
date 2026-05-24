using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Entities
{
    public class Warranty
    {
        public int Id { get; set; }
        public int PurchaseItemId { get; set; }
        public DateTime StartDate { get; set; }
        public int DurationMonths { get; set; }
        public string Status { get; set; } = "active";
        
        public PurchaseItem PurchaseItem { get; set; } = null!;
    }
}