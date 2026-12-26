using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    public class Ucretlendirme
    {
        [Key]
        public int UcretlendirmeID { get; set; }

        [Display(Name = "Seri No")]
        public string? UrunSeriNo { get; set; }

        public int? UrunTipID { get; set; }
        [ForeignKey("UrunTipID")]
        public UrunTip? UrunTip { get; set; }

        [Display(Name = "Ürün Tanımı")]
        public string? UrunTanimi { get; set; }

        [Display(Name = "Ürün Modeli")]
        public string? UrunModeli { get; set; }

        // Alış Para Tipi
        public int? AlisParaTipID { get; set; }
        [ForeignKey("AlisParaTipID")]
        public ParaTip? AlisParaTip { get; set; }

        // Satış Para Tipi
        public int? SatisParaTipID { get; set; }
        [ForeignKey("SatisParaTipID")]
        public ParaTip? SatisParaTip { get; set; }

        // Alış KDV Tipi
        public int? AlisKdvTipID { get; set; }
        [ForeignKey("AlisKdvTipID")]
        public KdvTip? AlisKdvTip { get; set; }

        // Satış KDV Tipi
        public int? SatisKdvTipID { get; set; }
        [ForeignKey("SatisKdvTipID")]
        public KdvTip? SatisKdvTip { get; set; }

        public int? ServisID { get; set; }
        [ForeignKey("ServisID")]
        public Servis? Servis { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Alış Fiyatı")]
        public decimal? AlisFiyati { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Satış Fiyatı")]
        public decimal? SatisFiyati { get; set; }

        public bool ServisRaporundaGizle { get; set; }
    }
}
