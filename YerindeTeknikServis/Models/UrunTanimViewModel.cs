using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class UrunTanimViewModel
    {
        [Display(Name = "Ürün Tanımı")]
        public string? UrunTanimi { get; set; }

        [Display(Name = "Ürün Seri No")]
        public string? UrunSeriNo { get; set; }
    }
}
