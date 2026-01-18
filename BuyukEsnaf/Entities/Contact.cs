namespace BuyukEsnaf.Entities
{
    public enum ContactType
    {
        Customer = 1,
        Supplier = 2,
        Employee = 3,
        Other = 4,
        Both = 5  // Hem müşteri hem tedarikçi
    }

    public class Contact
    {
        public int Id { get; set; }
        public ContactType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? TaxId { get; set; }
        public string? TaxOffice { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public int? DefaultDueDays { get; set; }  // Özellikle toptancı için vade günü
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
    }
}
