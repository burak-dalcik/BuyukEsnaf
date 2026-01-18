using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Models
{
    public class Fatura
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Fatura No")]
        [StringLength(50)]
        public string FaturaNo { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Fatura Tipi")]
        public FaturaTipi FaturaTipi { get; set; }

        [Required]
        [Display(Name = "Fatura Tarihi")]
        [DataType(DataType.Date)]
        public DateTime FaturaTarihi { get; set; } = DateTime.Now;

        [Required]
        [Display(Name = "Müşteri")]
        public int MusteriId { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Display(Name = "Toplam Tutar")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal ToplamTutar { get; set; }

        [Display(Name = "KDV Toplam")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal KdvToplam { get; set; }

        [Display(Name = "Genel Toplam")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal GenelToplam { get; set; }

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Navigation properties
        [Display(Name = "Müşteri")]
        public virtual Musteri Musteri { get; set; } = null!;
        public virtual ICollection<FaturaKalemi> FaturaKalemleri { get; set; } = new List<FaturaKalemi>();
    }
}
