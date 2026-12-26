using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class Login
    {
        [Key]
        public int LoginID { get; set; }
        [Required]
        public string KullaniciAdi { get; set; }
        [Required]
        public string Sifre  { get; set; }
    }
}
