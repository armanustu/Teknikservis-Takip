namespace YerindeTeknikServis.Models
{
    public class UcretGuncelleViewModel
    {
        public int? UcretlendirmeID { get; set; }
        public int? ServisID { get; set; }

        public int? UrunTipID { get; set; }
        public string? UrunTipAdi { get; set; }

        public string? UrunTanimi { get; set; } // Modeldeki tanımın doğru adı
        public string? UrunModeli { get; set; }
        public string? UrunSeriNo { get; set; }  // UrunSeriNo property adını burada doğru yazıyoruz

        public decimal? AlisFiyati { get; set; }
        public int? AlisParaTipID { get; set; }
        public string? AlisParaTipAdi { get; set; }
        public int? AlisKdvTipID { get; set; }
        public string? AlisKdvTipAdi { get; set; }

        public decimal? SatisFiyati { get; set; }
        public int? SatisParaTipID { get; set; }
        public string? SatisParaTipAdi { get; set; }
        public int? SatisKdvTipID { get; set; }
        public string? SatisKdvTipAdi { get; set; }

        public bool? ServisRaporundaGizle { get; set; }
    }
}
