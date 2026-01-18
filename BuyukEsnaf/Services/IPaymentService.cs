using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public interface IPaymentService
    {
        Task<Payment> CreateAsync(Payment payment);
        Task<Payment> AddAllocationAsync(int paymentId, PaymentAllocation allocation);
        Task<Payment?> GetByIdAsync(int id);
        Task UpdateRemainingTotalsAsync();
    }
}
