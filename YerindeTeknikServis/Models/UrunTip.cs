using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    // Bir ürüne asus, monitor, yazıcı.Ücretlendirmede bir ürün tipi seçilerek UrunTipine ücretlendirme uygulabilir
    public class UrunTip
    {
        [Key]
        [Display(Name = "Ürün Tipi ID")]
        public int UrunTipID { get; set; }

        [Display(Name = "Ürün Tipi")]
        public string? UrunTipAdi { get; set; }
       
    }
}
