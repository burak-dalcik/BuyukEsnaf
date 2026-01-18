namespace BuyukEsnaf.ViewModels
{
    public class ProfitLossViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal NetProfit { get; set; }
        public List<CategorySummary> CategorySummaries { get; set; } = new();
    }

    public class CategorySummary
    {
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal Amount { get; set; }
    }
}
