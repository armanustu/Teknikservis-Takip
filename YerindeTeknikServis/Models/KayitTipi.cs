using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    //Kurumsal müşteri,Tedacik firma,siparis noktaso,personel
  
    public class KayitTipi
    {
        [Key]
        [Display(Name = "Kayıt Tip ID")]
        public int KayitTipiID { get; set; }

        [Display(Name = "Müşteri Kayıt Tipi")]
        public string? KayitTipAdi { get; set; }

        [Display(Name = "Müşteriler")]
        public ICollection<Musteri>? Musteriler { get; set; } = new List<Musteri>();
    }

}
