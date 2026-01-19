using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InvoiceService> _logger;

        public InvoiceService(ApplicationDbContext context, ILogger<InvoiceService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Invoice> CreateDraftAsync(Invoice invoice)
        {
            invoice.Status = InvoiceStatus.Draft;
            invoice.CreatedAt = DateTime.UtcNow;
            _context.Invoices.Add(invoice);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Invoice draft created: {InvoiceId}", invoice.Id);
            return invoice;
        }

        public async Task<Invoice> AddLineAsync(int invoiceId, InvoiceLine line)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Lines)
                .FirstOrDefaultAsync(i => i.Id == invoiceId && i.DeletedAt == null);

            if (invoice == null)
                throw new ArgumentException("Invoice not found");

            if (invoice.Status != InvoiceStatus.Draft)
                throw new InvalidOperationException("Can only add lines to draft invoices");

            // Calculate line totals
            line.LineSubtotal = line.Quantity * line.UnitPrice;
            line.LineVat = line.LineSubtotal * (line.VatRate / 100);
            line.LineTotal = line.LineSubtotal + line.LineVat;

            line.InvoiceId = invoiceId;
            invoice.Lines.Add(line);
            await CalculateTotalsAsync(invoiceId);
            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice> RemoveLineAsync(int lineId)
        {
            var line = await _context.InvoiceLines
                .Include(l => l.Invoice)
                .FirstOrDefaultAsync(l => l.Id == lineId);

            if (line == null)
                throw new ArgumentException("Line not found");

            if (line.Invoice.Status != InvoiceStatus.Draft)
                throw new InvalidOperationException("Can only remove lines from draft invoices");

            var invoiceId = line.InvoiceId;
            _context.InvoiceLines.Remove(line);
            await CalculateTotalsAsync(invoiceId);
            await _context.SaveChangesAsync();

            var invoice = await GetByIdAsync(invoiceId);
            return invoice!;
        }

        public async Task<Invoice> CalculateTotalsAsync(int invoiceId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Lines)
                .FirstOrDefaultAsync(i => i.Id == invoiceId && i.DeletedAt == null);

            if (invoice == null)
                throw new ArgumentException("Invoice not found");

            invoice.Subtotal = invoice.Lines.Sum(l => l.LineSubtotal);
            invoice.VatTotal = invoice.Lines.Sum(l => l.LineVat);
            invoice.Total = invoice.Subtotal + invoice.VatTotal - invoice.DiscountTotal;
            invoice.RemainingTotal = invoice.Total - invoice.PaidTotal;

            await _context.SaveChangesAsync();
            return invoice;
        }

        public async Task<Invoice> IssueAsync(int invoiceId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Lines)
                .Include(i => i.Contact)
                .FirstOrDefaultAsync(i => i.Id == invoiceId && i.DeletedAt == null);

            if (invoice == null)
                throw new ArgumentException("Invoice not found");

            if (invoice.Status != InvoiceStatus.Draft)
                throw new InvalidOperationException("Can only issue draft invoices");

            if (!invoice.Lines.Any())
                throw new InvalidOperationException("Cannot issue invoice without lines");

            // Calculate totals
            await CalculateTotalsAsync(invoiceId);

            // Set due date if not set
            if (!invoice.DueDate.HasValue && invoice.Contact.DefaultDueDays.HasValue)
            {
                invoice.DueDate = invoice.IssueDate.AddDays(invoice.Contact.DefaultDueDays.Value);
            }

            invoice.Status = InvoiceStatus.Issued;
            invoice.PaidTotal = 0;
            invoice.RemainingTotal = invoice.Total;

            // Create ledger entries
            await CreateLedgerEntriesAsync(invoice);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Invoice issued: {InvoiceId}", invoiceId);
            return invoice;
        }

        public async Task<Invoice> CancelAsync(int invoiceId)
        {
            var invoice = await _context.Invoices
                .Include(i => i.Lines)
                .FirstOrDefaultAsync(i => i.Id == invoiceId && i.DeletedAt == null);

            if (invoice == null)
                throw new ArgumentException("Invoice not found");

            if (invoice.Status != InvoiceStatus.Issued)
                throw new InvalidOperationException("Can only cancel issued invoices");

            invoice.Status = InvoiceStatus.Cancelled;

            // Create reverse ledger entries
            await CreateReverseLedgerEntriesAsync(invoice);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Invoice cancelled: {InvoiceId}", invoiceId);
            return invoice;
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.Contact)
                .Include(i => i.Lines)
                .Include(i => i.PaymentAllocations)
                    .ThenInclude(pa => pa.Payment)
                .FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);
        }

        private Task CreateLedgerEntriesAsync(Invoice invoice)
        {
            // For Sale Invoice: Debit Contact (Alacak), Credit Revenue
            // For Purchase Invoice: Debit Expense, Credit Contact (Borç)

            if (invoice.Type == InvoiceType.Sale)
            {
                // Debit: Contact (Alacak)
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = invoice.IssueDate,
                    ContactId = invoice.ContactId,
                    SourceType = SourceType.Invoice,
                    SourceId = invoice.Id,
                    Direction = LedgerDirection.Debit,
                    Amount = invoice.Total,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else // Purchase
            {
                // Credit: Contact (Borç)
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = invoice.IssueDate,
                    ContactId = invoice.ContactId,
                    SourceType = SourceType.Invoice,
                    SourceId = invoice.Id,
                    Direction = LedgerDirection.Credit,
                    Amount = invoice.Total,
                    CreatedAt = DateTime.UtcNow
                });
            }
            return Task.CompletedTask;
        }

        private Task CreateReverseLedgerEntriesAsync(Invoice invoice)
        {
            // Reverse the original entries
            if (invoice.Type == InvoiceType.Sale)
            {
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = DateTime.UtcNow,
                    ContactId = invoice.ContactId,
                    SourceType = SourceType.Invoice,
                    SourceId = invoice.Id,
                    Direction = LedgerDirection.Credit,  // Reverse
                    Amount = invoice.Total,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = DateTime.UtcNow,
                    ContactId = invoice.ContactId,
                    SourceType = SourceType.Invoice,
                    SourceId = invoice.Id,
                    Direction = LedgerDirection.Debit,  // Reverse
                    Amount = invoice.Total,
                    CreatedAt = DateTime.UtcNow
                });
            }
            return Task.CompletedTask;
        }
    }
}
