using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BuyukEsnaf.Models
{
    public class FaturaKalemi
    {
        public int Id { get; set; }

        [Required]
        public int FaturaId { get; set; }

        [Required]
        [Display(Name = "Açıklama")]
        [StringLength(200)]
        public string Aciklama { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Miktar")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal Miktar { get; set; } = 1;

        [Required]
        [Display(Name = "Birim Fiyat")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal BirimFiyat { get; set; }

        [Required]
        [Display(Name = "KDV Oranı (%)")]
        [Column(TypeName = "decimal(5,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal KdvOrani { get; set; } = 20;

        [Display(Name = "Ara Toplam")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal AraToplam { get; set; }

        [Display(Name = "KDV Tutarı")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal KdvTutari { get; set; }

        [Display(Name = "Toplam")]
        [Column(TypeName = "decimal(18,2)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal Toplam { get; set; }

        // Navigation properties
        public virtual Fatura Fatura { get; set; } = null!;
    }
}
