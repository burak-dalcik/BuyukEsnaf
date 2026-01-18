using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public interface IInvoiceService
    {
        Task<Invoice> CreateDraftAsync(Invoice invoice);
        Task<Invoice> AddLineAsync(int invoiceId, InvoiceLine line);
        Task<Invoice> RemoveLineAsync(int lineId);
        Task<Invoice> CalculateTotalsAsync(int invoiceId);
        Task<Invoice> IssueAsync(int invoiceId);
        Task<Invoice> CancelAsync(int invoiceId);
        Task<Invoice?> GetByIdAsync(int id);
    }
}
