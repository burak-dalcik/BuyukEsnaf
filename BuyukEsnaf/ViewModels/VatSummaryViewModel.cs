namespace BuyukEsnaf.ViewModels
{
    public class VatSummaryViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal SaleVatTotal { get; set; }
        public decimal PurchaseVatTotal { get; set; }
        public decimal NetVat { get; set; }
    }
}
