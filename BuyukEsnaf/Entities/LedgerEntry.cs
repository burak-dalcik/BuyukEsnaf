using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Entities
{
    public enum SourceType
    {
        Invoice = 1,
        Document = 2,
        Payment = 3,
        Adjustment = 4
    }

    public enum LedgerDirection
    {
        Debit = 1,
        Credit = 2
    }

    public class LedgerEntry
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int? ContactId { get; set; }
        public int? AccountId { get; set; }
        public SourceType SourceType { get; set; }
        public int SourceId { get; set; }  // InvoiceId, DocumentId, PaymentId, etc.
        public LedgerDirection Direction { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public virtual Contact? Contact { get; set; }
        public virtual Account? Account { get; set; }
    }
}
