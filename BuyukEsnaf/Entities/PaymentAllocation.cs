using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Entities
{
    public enum TargetType
    {
        Invoice = 1,
        Document = 2
    }

    public class PaymentAllocation
    {
        public int Id { get; set; }
        public int PaymentId { get; set; }
        public TargetType TargetType { get; set; }
        public int TargetId { get; set; }  // InvoiceId veya DocumentId

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // Navigation
        public virtual Payment Payment { get; set; } = null!;
    }
}
