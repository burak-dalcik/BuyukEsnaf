using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BuyukEsnaf.Data;
using BuyukEsnaf.Entities;
using BuyukEsnaf.Services;

namespace BuyukEsnaf.Controllers
{
    public class InvoiceController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IInvoiceService _invoiceService;
        private readonly IWebHostEnvironment _environment;

        public InvoiceController(
            ApplicationDbContext context, 
            IInvoiceService invoiceService,
            IWebHostEnvironment environment)
        {
            _context = context;
            _invoiceService = invoiceService;
            _environment = environment;
        }

        // GET: Invoice
        public async Task<IActionResult> Index(InvoiceType? type = null)
        {
            var query = _context.Invoices
                .Include(i => i.Contact)
                .Where(i => i.DeletedAt == null);

            if (type.HasValue)
            {
                query = query.Where(i => i.Type == type.Value);
            }

            var invoices = await query
                .OrderByDescending(i => i.IssueDate)
                .ToListAsync();

            ViewBag.Type = type;
            return View(invoices);
        }

        // GET: Invoice/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invoice = await _context.Invoices
                .Include(i => i.Contact)
                .Include(i => i.Lines)
                .Include(i => i.PaymentAllocations)
                    .ThenInclude(pa => pa.Payment)
                .FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);

            if (invoice == null)
            {
                return NotFound();
            }

            var attachments = await _context.FileAttachments
                .Where(f => f.InvoiceId == id && f.DeletedAt == null)
                .ToListAsync();

            ViewData["Attachments"] = attachments;

            return View(invoice);
        }

        // GET: Invoice/Create
        public IActionResult Create(InvoiceType? type = null)
        {
            ViewData["ContactId"] = new SelectList(
                _context.Contacts.Where(c => c.DeletedAt == null && c.IsActive)
                    .OrderBy(c => c.Name), 
                "Id", "Name");

            var invoice = new Invoice
            {
                Type = type ?? InvoiceType.Purchase,
                IssueDate = DateTime.UtcNow,
                Status = InvoiceStatus.Draft
            };

            return View(invoice);
        }

        // POST: Invoice/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Type,Number,IssueDate,ContactId,Notes")] Invoice invoice)
        {
            if (ModelState.IsValid)
            {
                invoice.Status = InvoiceStatus.Draft;
                invoice.CreatedAt = DateTime.UtcNow;
                
                await _invoiceService.CreateDraftAsync(invoice);
                
                TempData["SuccessMessage"] = "Fatura taslağı oluşturuldu. Şimdi kalem ekleyebilirsiniz.";
                return RedirectToAction(nameof(Edit), new { id = invoice.Id });
            }

            ViewData["ContactId"] = new SelectList(
                _context.Contacts.Where(c => c.DeletedAt == null && c.IsActive)
                    .OrderBy(c => c.Name), 
                "Id", "Name", invoice.ContactId);

            return View(invoice);
        }

        // GET: Invoice/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invoice = await _context.Invoices
                .Include(i => i.Contact)
                .Include(i => i.Lines)
                .FirstOrDefaultAsync(i => i.Id == id && i.DeletedAt == null);

            if (invoice == null)
            {
                return NotFound();
            }

            var attachments = await _context.FileAttachments
                .Where(f => f.InvoiceId == id && f.DeletedAt == null)
                .ToListAsync();

            ViewData["ContactId"] = new SelectList(
                _context.Contacts.Where(c => c.DeletedAt == null && c.IsActive)
                    .OrderBy(c => c.Name), 
                "Id", "Name", invoice.ContactId);
            ViewData["Attachments"] = attachments;

            return View(invoice);
        }

        // POST: Invoice/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Type,Number,IssueDate,DueDate,ContactId,Notes,Status")] Invoice invoice)
        {
            if (id != invoice.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingInvoice = await _context.Invoices.FindAsync(id);
                    if (existingInvoice == null || existingInvoice.DeletedAt != null)
                    {
                        return NotFound();
                    }

                    existingInvoice.Number = invoice.Number;
                    existingInvoice.IssueDate = invoice.IssueDate;
                    existingInvoice.DueDate = invoice.DueDate;
                    existingInvoice.ContactId = invoice.ContactId;
                    existingInvoice.Notes = invoice.Notes;

                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Fatura güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvoiceExists(invoice.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ContactId"] = new SelectList(
                _context.Contacts.Where(c => c.DeletedAt == null && c.IsActive)
                    .OrderBy(c => c.Name), 
                "Id", "Name", invoice.ContactId);

            return View(invoice);
        }

        // POST: Invoice/AddLine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddLine(int invoiceId, [Bind("Description,Quantity,UnitPrice,VatRate")] InvoiceLine line)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _invoiceService.AddLineAsync(invoiceId, line);
                    TempData["SuccessMessage"] = "Fatura kalemi eklendi.";
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = ex.Message;
                }
            }
            return RedirectToAction(nameof(Edit), new { id = invoiceId });
        }

        // POST: Invoice/RemoveLine/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveLine(int id)
        {
            try
            {
                var invoice = await _invoiceService.RemoveLineAsync(id);
                TempData["SuccessMessage"] = "Fatura kalemi silindi.";
                return RedirectToAction(nameof(Edit), new { id = invoice.Id });
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Invoice/Issue/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Issue(int id)
        {
            try
            {
                await _invoiceService.IssueAsync(id);
                TempData["SuccessMessage"] = "Fatura kesildi ve kaydedildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Invoice/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var invoice = await _context.Invoices.FindAsync(id);
            if (invoice != null)
            {
                invoice.DeletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Fatura silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Invoice/UploadFile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(int invoiceId, IFormFile file, string? description)
        {
            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] = "Dosya seçilmedi.";
                return RedirectToAction(nameof(Edit), new { id = invoiceId });
            }

            // Dosya boyutu kontrolü (max 10MB)
            if (file.Length > 10 * 1024 * 1024)
            {
                TempData["ErrorMessage"] = "Dosya boyutu 10MB'dan büyük olamaz.";
                return RedirectToAction(nameof(Edit), new { id = invoiceId });
            }

            // İzin verilen dosya tipleri
            var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png", ".gif" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                TempData["ErrorMessage"] = "Sadece PDF, JPG, PNG ve GIF dosyaları yüklenebilir.";
                return RedirectToAction(nameof(Edit), new { id = invoiceId });
            }

            try
            {
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads", "invoices");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var attachment = new FileAttachment
                {
                    InvoiceId = invoiceId,
                    FileName = uniqueFileName,
                    OriginalFileName = file.FileName,
                    ContentType = file.ContentType,
                    FileSize = file.Length,
                    FilePath = $"/uploads/invoices/{uniqueFileName}",
                    Description = description,
                    UploadedAt = DateTime.UtcNow
                };

                _context.FileAttachments.Add(attachment);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Dosya başarıyla yüklendi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Dosya yüklenirken hata oluştu: {ex.Message}";
            }

            return RedirectToAction(nameof(Edit), new { id = invoiceId });
        }

        // GET: Invoice/DownloadFile/5
        public async Task<IActionResult> DownloadFile(int id)
        {
            var attachment = await _context.FileAttachments
                .FirstOrDefaultAsync(f => f.Id == id && f.DeletedAt == null);

            if (attachment == null)
            {
                return NotFound();
            }

            var filePath = Path.Combine(_environment.WebRootPath, attachment.FilePath.TrimStart('/'));
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, attachment.ContentType, attachment.OriginalFileName);
        }

        // POST: Invoice/DeleteFile/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var attachment = await _context.FileAttachments.FindAsync(id);
            if (attachment == null)
            {
                return NotFound();
            }

            var invoiceId = attachment.InvoiceId;

            // Soft delete
            attachment.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Dosya silindi.";
            return RedirectToAction(nameof(Edit), new { id = invoiceId });
        }

        private bool InvoiceExists(int id)
        {
            return _context.Invoices.Any(e => e.Id == id && e.DeletedAt == null);
        }
    }
}
