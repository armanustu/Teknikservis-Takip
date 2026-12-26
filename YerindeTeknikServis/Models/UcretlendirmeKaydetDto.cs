namespace YerindeTeknikServis.Models
{
    public class UcretlendirmeKaydetDto
    {
        public int ServisID { get; set; }
        public int? UrunTipID { get; set; }
        public string? UrunTanimi { get; set; }
        public string? UrunModeli { get; set; }
        public string? UrunSeriNo { get; set; }
        public decimal? AlisFiyati { get; set; }
        public int? AlisParaTipID { get; set; }
        public int? AlisKdvTipID { get; set; }
        public decimal? SatisFiyati { get; set; }
        public int? SatisParaTipID { get; set; }
        public int? SatisKdvTipID { get; set; }
        public bool UcretlendirmeRaporundaGizle { get; set; }
    }
}
