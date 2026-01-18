namespace BuyukEsnaf.Entities
{
    public enum AccountType
    {
        Cash = 1,
        Bank = 2
    }

    public class Account
    {
        public int Id { get; set; }
        public AccountType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Currency { get; set; } = "TRY";
        public decimal OpeningBalance { get; set; } = 0;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; set; }

        // Navigation
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
        public virtual ICollection<LedgerEntry> LedgerEntries { get; set; } = new List<LedgerEntry>();
    }
}
