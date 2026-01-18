using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;
using BuyukEsnaf.ViewModels;

namespace BuyukEsnaf.Services
{
    public class ReportingService : IReportingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ReportingService> _logger;

        public ReportingService(ApplicationDbContext context, ILogger<ReportingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<AgingReportViewModel> GetAgingReportAsync(ContactType? contactType = null)
        {
            var query = _context.LedgerEntries
                .Include(le => le.Contact)
                .Where(le => le.ContactId != null);

            if (contactType.HasValue)
            {
                query = query.Where(le => le.Contact!.Type == contactType.Value);
            }

            var entries = await query.ToListAsync();

            var report = new AgingReportViewModel
            {
                ContactType = contactType,
                Items = new List<AgingReportItem>()
            };

            var today = DateTime.UtcNow.Date;
            var contactGroups = entries
                .Where(e => e.Contact != null && e.Contact.DeletedAt == null)
                .GroupBy(e => e.ContactId!.Value);

            foreach (var group in contactGroups)
            {
                var contact = group.First().Contact!;
                var balance = GetContactBalanceAsync(contact.Id).Result;

                if (balance == 0) continue;

                var invoices = await _context.Invoices
                    .Where(i => i.ContactId == contact.Id && 
                               i.Status == InvoiceStatus.Issued && 
                               i.DeletedAt == null &&
                               i.RemainingTotal > 0)
                    .ToListAsync();

                var documents = await _context.Documents
                    .Where(d => d.ContactId == contact.Id && 
                               d.Status == DocumentStatus.Issued && 
                               d.DeletedAt == null &&
                               d.RemainingTotal > 0)
                    .ToListAsync();

                var allItems = invoices.Select(i => new { i.DueDate, i.RemainingTotal })
                    .Concat(documents.Select(d => new { d.DueDate, RemainingTotal = d.RemainingTotal }))
                    .Where(x => x.DueDate.HasValue)
                    .ToList();

                var current = allItems.Where(x => x.DueDate!.Value >= today).Sum(x => x.RemainingTotal);
                var days30 = allItems.Where(x => x.DueDate!.Value < today && x.DueDate.Value >= today.AddDays(-30)).Sum(x => x.RemainingTotal);
                var days60 = allItems.Where(x => x.DueDate!.Value < today.AddDays(-30) && x.DueDate.Value >= today.AddDays(-60)).Sum(x => x.RemainingTotal);
                var days90 = allItems.Where(x => x.DueDate!.Value < today.AddDays(-60) && x.DueDate.Value >= today.AddDays(-90)).Sum(x => x.RemainingTotal);
                var over90 = allItems.Where(x => x.DueDate!.Value < today.AddDays(-90)).Sum(x => x.RemainingTotal);

                report.Items.Add(new AgingReportItem
                {
                    ContactId = contact.Id,
                    ContactName = contact.Name,
                    ContactType = contact.Type,
                    Current = current,
                    Days30 = days30,
                    Days60 = days60,
                    Days90 = days90,
                    Over90 = over90,
                    Total = current + days30 + days60 + days90 + over90
                });
            }

            return report;
        }

        public async Task<VatSummaryViewModel> GetVatSummaryAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
            var end = endDate ?? DateTime.UtcNow;

            var saleInvoices = await _context.Invoices
                .Where(i => i.Type == InvoiceType.Sale && 
                           i.Status == InvoiceStatus.Issued && 
                           i.DeletedAt == null &&
                           i.IssueDate >= start && i.IssueDate <= end)
                .ToListAsync();

            var purchaseInvoices = await _context.Invoices
                .Where(i => i.Type == InvoiceType.Purchase && 
                           i.Status == InvoiceStatus.Issued && 
                           i.DeletedAt == null &&
                           i.IssueDate >= start && i.IssueDate <= end)
                .ToListAsync();

            return new VatSummaryViewModel
            {
                StartDate = start,
                EndDate = end,
                SaleVatTotal = saleInvoices.Sum(i => i.VatTotal),
                PurchaseVatTotal = purchaseInvoices.Sum(i => i.VatTotal),
                NetVat = saleInvoices.Sum(i => i.VatTotal) - purchaseInvoices.Sum(i => i.VatTotal)
            };
        }

        public async Task<ProfitLossViewModel> GetProfitLossAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
            var end = endDate ?? DateTime.UtcNow;

            var incomeDocuments = await _context.Documents
                .Include(d => d.Category)
                .Where(d => d.DocumentType == DocumentType.Income && 
                           d.Status == DocumentStatus.Issued && 
                           d.DeletedAt == null &&
                           d.Date >= start && d.Date <= end)
                .ToListAsync();

            var expenseDocuments = await _context.Documents
                .Include(d => d.Category)
                .Where(d => (d.DocumentType == DocumentType.Expense || 
                            d.DocumentType == DocumentType.Payroll || 
                            d.DocumentType == DocumentType.Tax) && 
                           d.Status == DocumentStatus.Issued && 
                           d.DeletedAt == null &&
                           d.Date >= start && d.Date <= end)
                .ToListAsync();

            var saleInvoices = await _context.Invoices
                .Where(i => i.Type == InvoiceType.Sale && 
                           i.Status == InvoiceStatus.Issued && 
                           i.DeletedAt == null &&
                           i.IssueDate >= start && i.IssueDate <= end)
                .ToListAsync();

            var purchaseInvoices = await _context.Invoices
                .Where(i => i.Type == InvoiceType.Purchase && 
                           i.Status == InvoiceStatus.Issued && 
                           i.DeletedAt == null &&
                           i.IssueDate >= start && i.IssueDate <= end)
                .ToListAsync();

            var income = saleInvoices.Sum(i => i.Total) + incomeDocuments.Sum(d => d.Total);
            var expenses = purchaseInvoices.Sum(i => i.Total) + expenseDocuments.Sum(d => d.Total);

            var categoryGroups = expenseDocuments
                .GroupBy(d => d.CategoryId)
                .Select(g => new CategorySummary
                {
                    CategoryId = g.Key,
                    CategoryName = g.First().Category?.Name ?? "Kategori Yok",
                    Amount = g.Sum(d => d.Total)
                })
                .ToList();

            return new ProfitLossViewModel
            {
                StartDate = start,
                EndDate = end,
                TotalIncome = income,
                TotalExpenses = expenses,
                NetProfit = income - expenses,
                CategorySummaries = categoryGroups
            };
        }

        public async Task<decimal> GetContactBalanceAsync(int contactId)
        {
            var debitTotal = await _context.LedgerEntries
                .Where(le => le.ContactId == contactId && le.Direction == LedgerDirection.Debit)
                .SumAsync(le => le.Amount);

            var creditTotal = await _context.LedgerEntries
                .Where(le => le.ContactId == contactId && le.Direction == LedgerDirection.Credit)
                .SumAsync(le => le.Amount);

            return debitTotal - creditTotal;
        }

        public async Task<decimal> GetAccountBalanceAsync(int accountId)
        {
            var account = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == accountId && a.DeletedAt == null);

            if (account == null) return 0;

            var debitTotal = await _context.LedgerEntries
                .Where(le => le.AccountId == accountId && le.Direction == LedgerDirection.Debit)
                .SumAsync(le => le.Amount);

            var creditTotal = await _context.LedgerEntries
                .Where(le => le.AccountId == accountId && le.Direction == LedgerDirection.Credit)
                .SumAsync(le => le.Amount);

            return account.OpeningBalance + debitTotal - creditTotal;
        }
    }
}
