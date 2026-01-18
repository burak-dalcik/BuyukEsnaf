using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Entities
{
    public enum DocumentType
    {
        Expense = 1,
        Income = 2,
        Payroll = 3,
        Tax = 4,
        Adjustment = 5
    }

    public enum DocumentStatus
    {
        Draft = 1,
        Issued = 2,
        Cancelled = 3
    }

    public class Document
    {
        public int Id { get; set; }
        public DocumentType DocumentType { get; set; }
        public string? Number { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }
        public int? ContactId { get; set; }  // Maaşta employee, kira için ev sahibi vs
        public int? CategoryId { get; set; }
        public string Description { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal VatTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; } = 0;

        public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

        [Column(TypeName = "decimal(18,2)")]
        public decimal PaidTotal { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal RemainingTotal { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public virtual Contact? Contact { get; set; }
        public virtual Category? Category { get; set; }
        public virtual ICollection<PaymentAllocation> PaymentAllocations { get; set; } = new List<PaymentAllocation>();
    }
}
