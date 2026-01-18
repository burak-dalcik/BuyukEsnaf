using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Entities
{
    public enum PaymentDirection
    {
        In = 1,   // Tahsilat
        Out = 2   // Ödeme
    }

    public enum PaymentMethod
    {
        Cash = 1,
        Transfer = 2,
        Card = 3
    }

    public class Payment
    {
        public int Id { get; set; }
        public PaymentDirection Direction { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public int? ContactId { get; set; }  // Tahsilat/ödeme kime
        public int AccountId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; } = PaymentMethod.Cash;
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public virtual Contact? Contact { get; set; }
        public virtual Account Account { get; set; } = null!;
        public virtual ICollection<PaymentAllocation> Allocations { get; set; } = new List<PaymentAllocation>();
    }
}
