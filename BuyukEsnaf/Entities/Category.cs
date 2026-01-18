namespace BuyukEsnaf.Entities
{
    public enum CategoryType
    {
        Expense = 1,
        Income = 2,
        Payroll = 3,
        Tax = 4,
        Other = 5
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public CategoryType Type { get; set; }
        public bool IsActive { get; set; } = true;

        // Navigation
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }
}
