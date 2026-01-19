using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(ApplicationDbContext context, ILogger<PaymentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Payment> CreateAsync(Payment payment)
        {
            payment.CreatedAt = DateTime.UtcNow;
            _context.Payments.Add(payment);

            // Create ledger entry
            await CreateLedgerEntryAsync(payment);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Payment created: {PaymentId}", payment.Id);
            return payment;
        }

        public async Task<Payment> AddAllocationAsync(int paymentId, PaymentAllocation allocation)
        {
            var payment = await _context.Payments
                .Include(p => p.Allocations)
                .FirstOrDefaultAsync(p => p.Id == paymentId && p.DeletedAt == null);

            if (payment == null)
                throw new ArgumentException("Payment not found");

            allocation.PaymentId = paymentId;
            payment.Allocations.Add(allocation);

            // Update target's paid/remaining totals
            if (allocation.TargetType == TargetType.Invoice)
            {
                var invoice = await _context.Invoices
                    .FirstOrDefaultAsync(i => i.Id == allocation.TargetId && i.DeletedAt == null);
                if (invoice != null)
                {
                    invoice.PaidTotal += allocation.Amount;
                    invoice.RemainingTotal = invoice.Total - invoice.PaidTotal;
                }
            }
            else if (allocation.TargetType == TargetType.Document)
            {
                var document = await _context.Documents
                    .FirstOrDefaultAsync(d => d.Id == allocation.TargetId && d.DeletedAt == null);
                if (document != null)
                {
                    document.PaidTotal += allocation.Amount;
                    document.RemainingTotal = document.Total - document.PaidTotal;
                }
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Payment allocation added: {PaymentId} -> {TargetType} {TargetId}", 
                paymentId, allocation.TargetType, allocation.TargetId);
            return payment;
        }

        public async Task<Payment?> GetByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Contact)
                .Include(p => p.Account)
                .Include(p => p.Allocations)
                .FirstOrDefaultAsync(p => p.Id == id && p.DeletedAt == null);
        }

        public async Task UpdateRemainingTotalsAsync()
        {
            // Update all invoices
            var invoices = await _context.Invoices
                .Where(i => i.Status == InvoiceStatus.Issued && i.DeletedAt == null)
                .ToListAsync();

            foreach (var invoice in invoices)
            {
                var paidTotal = await _context.PaymentAllocations
                    .Where(pa => pa.TargetType == TargetType.Invoice && pa.TargetId == invoice.Id)
                    .SumAsync(pa => pa.Amount);

                invoice.PaidTotal = paidTotal;
                invoice.RemainingTotal = invoice.Total - invoice.PaidTotal;
            }

            // Update all documents
            var documents = await _context.Documents
                .Where(d => d.Status == DocumentStatus.Issued && d.DeletedAt == null)
                .ToListAsync();

            foreach (var document in documents)
            {
                var paidTotal = await _context.PaymentAllocations
                    .Where(pa => pa.TargetType == TargetType.Document && pa.TargetId == document.Id)
                    .SumAsync(pa => pa.Amount);

                document.PaidTotal = paidTotal;
                document.RemainingTotal = document.Total - document.PaidTotal;
            }

            await _context.SaveChangesAsync();
        }

        private Task CreateLedgerEntryAsync(Payment payment)
        {
            // In payment: Debit Account, Credit Contact (if exists)
            // Out payment: Debit Contact (if exists), Credit Account

            if (payment.Direction == PaymentDirection.In)
            {
                // Debit: Account
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = payment.Date,
                    AccountId = payment.AccountId,
                    SourceType = SourceType.Payment,
                    SourceId = payment.Id,
                    Direction = LedgerDirection.Debit,
                    Amount = payment.Amount,
                    CreatedAt = DateTime.UtcNow
                });

                // Credit: Contact (if exists)
                if (payment.ContactId.HasValue)
                {
                    _context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = payment.Date,
                        ContactId = payment.ContactId,
                        AccountId = payment.AccountId,
                        SourceType = SourceType.Payment,
                        SourceId = payment.Id,
                        Direction = LedgerDirection.Credit,
                        Amount = payment.Amount,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            else // Out
            {
                // Debit: Contact (if exists)
                if (payment.ContactId.HasValue)
                {
                    _context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = payment.Date,
                        ContactId = payment.ContactId,
                        AccountId = payment.AccountId,
                        SourceType = SourceType.Payment,
                        SourceId = payment.Id,
                        Direction = LedgerDirection.Debit,
                        Amount = payment.Amount,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                // Credit: Account
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = payment.Date,
                    AccountId = payment.AccountId,
                    SourceType = SourceType.Payment,
                    SourceId = payment.Id,
                    Direction = LedgerDirection.Credit,
                    Amount = payment.Amount,
                    CreatedAt = DateTime.UtcNow
                });
            }
            return Task.CompletedTask;
        }
    }
}
