using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class MusteriIletisim
    {
        [Key]
        [Display(Name = "Müşteri İletişim ID")]
        public int MusteriIletisimID { get; set; }

        [Display(Name = "Sabit Hat 1")]
        public string? SabitHat1 { get; set; }

        [Display(Name = "Sabit Hat 2")]
        public string? SabitHat2 { get; set; }

        [Display(Name = "Faks")]
        public string? MusteriFax { get; set; }

        [Display(Name = "Diğer İletişim")]
        public string? MusteriDigeriletisim { get; set; }

        [Display(Name = "Müşteri ID")]
        public int? MusteriID { get; set; }

        [ForeignKey("MusteriID")]
        [Display(Name = "Müşteri")]
        public Musteri? Musteri { get; set; }
    }
}
