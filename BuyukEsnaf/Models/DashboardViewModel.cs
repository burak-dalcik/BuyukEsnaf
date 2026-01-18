using BuyukEsnaf.Models;

namespace BuyukEsnaf.Models
{
    public class DashboardViewModel
    {
        public int ToplamMusteri { get; set; }
        public int ToplamFatura { get; set; }
        public int ToplamGelenFatura { get; set; }
        public int ToplamGidenFatura { get; set; }
        public decimal ToplamGelenTutar { get; set; }
        public decimal ToplamGidenTutar { get; set; }
        public List<Fatura> SonFaturalar { get; set; } = new();
    }
}
