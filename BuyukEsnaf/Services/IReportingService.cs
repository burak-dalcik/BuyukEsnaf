using BuyukEsnaf.ViewModels;
using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public interface IReportingService
    {
        Task<AgingReportViewModel> GetAgingReportAsync(ContactType? contactType = null);
        Task<VatSummaryViewModel> GetVatSummaryAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<ProfitLossViewModel> GetProfitLossAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<decimal> GetContactBalanceAsync(int contactId);
        Task<decimal> GetAccountBalanceAsync(int accountId);
    }
}
