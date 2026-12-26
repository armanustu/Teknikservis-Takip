using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class KdvTip
    {
        [Key]
        [Display(Name = "KDV Tipi ID")]
        public int KdvTipID { get; set; }

        [Display(Name = "KDV Tipi")]
        public String? KdvTipAdi { get; set; }

        //[Display(Name = "Ücretlendirmeler")]
        //public ICollection<Ucretlendirme>? Ucretlendirmeler { get; set; } = new List<Ucretlendirme>();
        // Alış ilişkisi
        public ICollection<Ucretlendirme>? AlisUcretlendirmeler { get; set; }

        // Satış ilişkisi
        public ICollection<Ucretlendirme>? SatisUcretlendirmeler { get; set; }
    }
}
