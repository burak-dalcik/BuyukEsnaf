using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Entities
{
    public enum InvoiceType
    {
        Sale = 1,
        Purchase = 2
    }

    public enum InvoiceStatus
    {
        Draft = 1,
        Issued = 2,
        Cancelled = 3
    }

    public class Invoice
    {
        public int Id { get; set; }
        public InvoiceType Type { get; set; }
        public string Number { get; set; } = string.Empty;
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        public int ContactId { get; set; }
        public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingTotal { get; set; } = 0;

        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public virtual Contact Contact { get; set; } = null!;
        public virtual ICollection<InvoiceLine> Lines { get; set; } = new List<InvoiceLine>();
        public virtual ICollection<PaymentAllocation> PaymentAllocations { get; set; } = new List<PaymentAllocation>();
    }
}
