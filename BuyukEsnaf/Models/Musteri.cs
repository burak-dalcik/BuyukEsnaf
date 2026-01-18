using System.ComponentModel.DataAnnotations;

namespace BuyukEsnaf.Models
{
    public class Musteri
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Müşteri adı zorunludur")]
        [Display(Name = "Müşteri Adı")]
        [StringLength(200)]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Vergi No")]
        [StringLength(20)]
        public string? VergiNo { get; set; }

        [Display(Name = "Vergi Dairesi")]
        [StringLength(100)]
        public string? VergiDairesi { get; set; }

        [Display(Name = "Telefon")]
        [StringLength(20)]
        public string? Telefon { get; set; }

        [Display(Name = "E-posta")]
        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        [Display(Name = "Adres")]
        [StringLength(500)]
        public string? Adres { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Fatura> Faturalar { get; set; } = new List<Fatura>();
    }
}
