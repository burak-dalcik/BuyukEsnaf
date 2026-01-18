using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BuyukEsnaf.Data;
using BuyukEsnaf.Models;

namespace BuyukEsnaf.Controllers
{
    public class FaturaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public FaturaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Fatura
        public async Task<IActionResult> Index()
        {
            var faturalar = await _context.Faturalar
                .Include(f => f.Musteri)
                .OrderByDescending(f => f.FaturaTarihi)
                .ToListAsync();
            return View(faturalar);
        }

        // GET: Fatura/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fatura = await _context.Faturalar
                .Include(f => f.Musteri)
                .Include(f => f.FaturaKalemleri)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (fatura == null)
            {
                return NotFound();
            }

            return View(fatura);
        }

        // GET: Fatura/Create
        public IActionResult Create()
        {
            ViewData["MusteriId"] = new SelectList(_context.Musteriler, "Id", "Ad");
            return View();
        }

        // POST: Fatura/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FaturaNo,FaturaTipi,FaturaTarihi,MusteriId,Aciklama")] Fatura fatura)
        {
            if (ModelState.IsValid)
            {
                fatura.OlusturmaTarihi = DateTime.Now;
                fatura.ToplamTutar = 0;
                fatura.KdvToplam = 0;
                fatura.GenelToplam = 0;
                
                _context.Add(fatura);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Fatura başarıyla oluşturuldu. Şimdi fatura kalemlerini ekleyebilirsiniz.";
                return RedirectToAction(nameof(Edit), new { id = fatura.Id });
            }
            ViewData["MusteriId"] = new SelectList(_context.Musteriler, "Id", "Ad", fatura.MusteriId);
            return View(fatura);
        }

        // GET: Fatura/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fatura = await _context.Faturalar
                .Include(f => f.Musteri)
                .Include(f => f.FaturaKalemleri)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fatura == null)
            {
                return NotFound();
            }

            ViewData["MusteriId"] = new SelectList(_context.Musteriler, "Id", "Ad", fatura.MusteriId);
            return View(fatura);
        }

        // POST: Fatura/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FaturaNo,FaturaTipi,FaturaTarihi,MusteriId,Aciklama,OlusturmaTarihi")] Fatura fatura)
        {
            if (id != fatura.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Fatura kalemlerinden toplamları hesapla
                    var kalemler = await _context.FaturaKalemleri
                        .Where(k => k.FaturaId == fatura.Id)
                        .ToListAsync();

                    fatura.ToplamTutar = kalemler.Sum(k => k.AraToplam);
                    fatura.KdvToplam = kalemler.Sum(k => k.KdvTutari);
                    fatura.GenelToplam = kalemler.Sum(k => k.Toplam);

                    _context.Update(fatura);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Fatura başarıyla güncellendi.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FaturaExists(fatura.Id))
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
            ViewData["MusteriId"] = new SelectList(_context.Musteriler, "Id", "Ad", fatura.MusteriId);
            return View(fatura);
        }

        // GET: Fatura/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fatura = await _context.Faturalar
                .Include(f => f.Musteri)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fatura == null)
            {
                return NotFound();
            }

            return View(fatura);
        }

        // POST: Fatura/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fatura = await _context.Faturalar.FindAsync(id);
            if (fatura != null)
            {
                _context.Faturalar.Remove(fatura);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Fatura başarıyla silindi.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Fatura/AddKalem/5
        public async Task<IActionResult> AddKalem(int? faturaId)
        {
            if (faturaId == null)
            {
                return NotFound();
            }

            var fatura = await _context.Faturalar
                .Include(f => f.Musteri)
                .FirstOrDefaultAsync(f => f.Id == faturaId);

            if (fatura == null)
            {
                return NotFound();
            }

            ViewBag.Fatura = fatura;
            return View();
        }

        // POST: Fatura/AddKalem
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddKalem([Bind("Aciklama,Miktar,BirimFiyat,KdvOrani")] FaturaKalemi kalem, int faturaId)
        {
            if (ModelState.IsValid)
            {
                kalem.FaturaId = faturaId;
                kalem.AraToplam = kalem.Miktar * kalem.BirimFiyat;
                kalem.KdvTutari = kalem.AraToplam * (kalem.KdvOrani / 100);
                kalem.Toplam = kalem.AraToplam + kalem.KdvTutari;

                _context.Add(kalem);
                await _context.SaveChangesAsync();

                // Fatura toplamlarını güncelle
                var fatura = await _context.Faturalar.FindAsync(faturaId);
                if (fatura != null)
                {
                    var kalemler = await _context.FaturaKalemleri
                        .Where(k => k.FaturaId == faturaId)
                        .ToListAsync();

                    fatura.ToplamTutar = kalemler.Sum(k => k.AraToplam);
                    fatura.KdvToplam = kalemler.Sum(k => k.KdvTutari);
                    fatura.GenelToplam = kalemler.Sum(k => k.Toplam);
                    await _context.SaveChangesAsync();
                }

                TempData["SuccessMessage"] = "Fatura kalemi başarıyla eklendi.";
                return RedirectToAction(nameof(Edit), new { id = faturaId });
            }

            var faturaForView = await _context.Faturalar
                .Include(f => f.Musteri)
                .FirstOrDefaultAsync(f => f.Id == faturaId);
            ViewBag.Fatura = faturaForView;
            return View(kalem);
        }

        // POST: Fatura/DeleteKalem/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteKalem(int id)
        {
            var kalem = await _context.FaturaKalemleri
                .Include(k => k.Fatura)
                .FirstOrDefaultAsync(k => k.Id == id);

            if (kalem == null)
            {
                return NotFound();
            }

            var faturaId = kalem.FaturaId;
            _context.FaturaKalemleri.Remove(kalem);
            await _context.SaveChangesAsync();

            // Fatura toplamlarını güncelle
            var fatura = await _context.Faturalar.FindAsync(faturaId);
            if (fatura != null)
            {
                var kalemler = await _context.FaturaKalemleri
                    .Where(k => k.FaturaId == faturaId)
                    .ToListAsync();

                fatura.ToplamTutar = kalemler.Sum(k => k.AraToplam);
                fatura.KdvToplam = kalemler.Sum(k => k.KdvTutari);
                fatura.GenelToplam = kalemler.Sum(k => k.Toplam);
                await _context.SaveChangesAsync();
            }

            TempData["SuccessMessage"] = "Fatura kalemi başarıyla silindi.";
            return RedirectToAction(nameof(Edit), new { id = faturaId });
        }

        private bool FaturaExists(int id)
        {
            return _context.Faturalar.Any(e => e.Id == id);
        }
    }
}
