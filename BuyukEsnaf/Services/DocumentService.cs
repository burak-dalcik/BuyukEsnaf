using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;

namespace BuyukEsnaf.Services
{
    public class DocumentService : IDocumentService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DocumentService> _logger;

        public DocumentService(ApplicationDbContext context, ILogger<DocumentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Document> CreateDraftAsync(Document document)
        {
            document.Status = DocumentStatus.Draft;
            document.CreatedAt = DateTime.UtcNow;
            _context.Documents.Add(document);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Document draft created: {DocumentId}", document.Id);
            return document;
        }

        public async Task<Document> IssueAsync(int documentId)
        {
            var document = await _context.Documents
                .Include(d => d.Contact)
                .FirstOrDefaultAsync(d => d.Id == documentId && d.DeletedAt == null);

            if (document == null)
                throw new ArgumentException("Document not found");

            if (document.Status != DocumentStatus.Draft)
                throw new InvalidOperationException("Can only issue draft documents");

            // Calculate totals if not set
            if (document.Total == 0)
            {
                document.Total = document.Subtotal + document.VatTotal;
            }

            // Set due date if not set and contact has default due days
            if (!document.DueDate.HasValue && document.ContactId.HasValue && document.Contact?.DefaultDueDays.HasValue == true)
            {
                document.DueDate = document.Date.AddDays(document.Contact.DefaultDueDays.Value);
            }

            document.Status = DocumentStatus.Issued;
            document.PaidTotal = 0;
            document.RemainingTotal = document.Total;

            // Create ledger entries
            await CreateLedgerEntriesAsync(document);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Document issued: {DocumentId}", documentId);
            return document;
        }

        public async Task<Document> CancelAsync(int documentId)
        {
            var document = await _context.Documents
                .Include(d => d.Contact)
                .FirstOrDefaultAsync(d => d.Id == documentId && d.DeletedAt == null);

            if (document == null)
                throw new ArgumentException("Document not found");

            if (document.Status != DocumentStatus.Issued)
                throw new InvalidOperationException("Can only cancel issued documents");

            document.Status = DocumentStatus.Cancelled;

            // Create reverse ledger entries
            await CreateReverseLedgerEntriesAsync(document);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Document cancelled: {DocumentId}", documentId);
            return document;
        }

        public async Task<Document?> GetByIdAsync(int id)
        {
            return await _context.Documents
                .Include(d => d.Contact)
                .Include(d => d.Category)
                .Include(d => d.PaymentAllocations)
                    .ThenInclude(pa => pa.Payment)
                .FirstOrDefaultAsync(d => d.Id == id && d.DeletedAt == null);
        }

        private Task CreateLedgerEntriesAsync(Document document)
        {
            // Expense: Debit Expense, Credit Contact (if exists) or Account
            // Income: Debit Contact (if exists) or Account, Credit Income
            // Payroll: Debit Payroll Expense, Credit Contact (Employee)
            // Tax: Debit Tax Expense, Credit Contact (if exists)

            var isExpense = document.DocumentType == DocumentType.Expense || 
                           document.DocumentType == DocumentType.Payroll || 
                           document.DocumentType == DocumentType.Tax;

            if (isExpense)
            {
                // Debit: Expense
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = document.Date,
                    ContactId = document.ContactId,
                    SourceType = SourceType.Document,
                    SourceId = document.Id,
                    Direction = LedgerDirection.Debit,
                    Amount = document.Total,
                    CreatedAt = DateTime.UtcNow
                });

                // Credit: Contact (if exists) or Account
                if (document.ContactId.HasValue)
                {
                    _context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = document.Date,
                        ContactId = document.ContactId,
                        SourceType = SourceType.Document,
                        SourceId = document.Id,
                        Direction = LedgerDirection.Credit,
                        Amount = document.Total,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            else // Income
            {
                // Debit: Contact (if exists) or Account
                if (document.ContactId.HasValue)
                {
                    _context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = document.Date,
                        ContactId = document.ContactId,
                        SourceType = SourceType.Document,
                        SourceId = document.Id,
                        Direction = LedgerDirection.Debit,
                        Amount = document.Total,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                // Credit: Income
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = document.Date,
                    ContactId = document.ContactId,
                    SourceType = SourceType.Document,
                    SourceId = document.Id,
                    Direction = LedgerDirection.Credit,
                    Amount = document.Total,
                    CreatedAt = DateTime.UtcNow
                });
            }
            return Task.CompletedTask;
        }

        private Task CreateReverseLedgerEntriesAsync(Document document)
        {
            // Reverse all entries
            var isExpense = document.DocumentType == DocumentType.Expense || 
                           document.DocumentType == DocumentType.Payroll || 
                           document.DocumentType == DocumentType.Tax;

            if (isExpense)
            {
                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = DateTime.UtcNow,
                    ContactId = document.ContactId,
                    SourceType = SourceType.Document,
                    SourceId = document.Id,
                    Direction = LedgerDirection.Credit,  // Reverse
                    Amount = document.Total,
                    CreatedAt = DateTime.UtcNow
                });

                if (document.ContactId.HasValue)
                {
                    _context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = DateTime.UtcNow,
                        ContactId = document.ContactId,
                        SourceType = SourceType.Document,
                        SourceId = document.Id,
                        Direction = LedgerDirection.Debit,  // Reverse
                        Amount = document.Total,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
            else
            {
                if (document.ContactId.HasValue)
                {
                    _context.LedgerEntries.Add(new LedgerEntry
                    {
                        Date = DateTime.UtcNow,
                        ContactId = document.ContactId,
                        SourceType = SourceType.Document,
                        SourceId = document.Id,
                        Direction = LedgerDirection.Credit,  // Reverse
                        Amount = document.Total,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _context.LedgerEntries.Add(new LedgerEntry
                {
                    Date = DateTime.UtcNow,
                    ContactId = document.ContactId,
                    SourceType = SourceType.Document,
                    SourceId = document.Id,
                    Direction = LedgerDirection.Debit,  // Reverse
                    Amount = document.Total,
                    CreatedAt = DateTime.UtcNow
                });
            }
            return Task.CompletedTask;
        }
    }
}
