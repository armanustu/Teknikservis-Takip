using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    //Urun ile UrunTipini karıştırma Urun müşteriye eklendir Uruntipi ücretlendirme kayıt olunur
    public class Urun
    {
        [Key]
        [Display(Name = "Ürün ID")]
        public int UrunID { get; set; }

        [Display(Name = "Ürün Markası")]
        public string? UrunMarkasi { get; set; }

        [Display(Name = "Ürün Modeli")]
        public string? UrunModeli { get; set; }

        [Display(Name = "Ürün Seri No")]
        public string? UrunSeriNo { get; set; }

        [Display(Name = "Müşteri ID")]
        public int MusteriID { get; set; }
        [ForeignKey("MusteriID")]
        public Musteri? Musteri { get; set; }
        public bool AktifMi { get; set; } = true;
    }
}
