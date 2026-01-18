using BuyukEsnaf.Entities;

namespace BuyukEsnaf.ViewModels
{
    public class AgingReportViewModel
    {
        public ContactType? ContactType { get; set; }
        public List<AgingReportItem> Items { get; set; } = new();
    }

    public class AgingReportItem
    {
        public int ContactId { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public ContactType ContactType { get; set; }
        public decimal Current { get; set; }
        public decimal Days30 { get; set; }
        public decimal Days60 { get; set; }
        public decimal Days90 { get; set; }
        public decimal Over90 { get; set; }
        public decimal Total { get; set; }
    }
}
