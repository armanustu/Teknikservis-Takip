using Microsoft.AspNetCore.Mvc.Rendering;

namespace YerindeTeknikServis.Models
{
    public class UcretlendirmeViewModel
    {
        public int ServisID { get; set; }
        public string? UrunTanimi { get; set; }
        public string? UrunModeli { get; set; }
        public string? UrunSeriNo { get; set; }
        public int? KdvTipID { get; set; }
        public int? ParaTipID { get; set; }
        public int? UrunTipID { get; set; }
        public decimal AlisFiyati { get; set; }
        public decimal SatisFiyati { get; set; }
        public bool UcretlendirmeRaporundaGizle { get; set; }
        public List<SelectListItem> KdvTipler { get; set; } = new();
        public List<SelectListItem> ParaTipler { get; set; } = new();
        public List<SelectListItem> UrunTipler { get; set; } = new();




        public int? AlisParaTipID { get; set; }
        public int? AlisKdvTipID { get; set; }
        //public decimal? SatisFiyati { get; set; }
        public int? SatisParaTipID { get; set; }
        public int? SatisKdvTipID { get; set; }
        public int UcretlendirmeID { get; set; }
        public bool ServisRaporundaGizle { get; set; }
    }
}



