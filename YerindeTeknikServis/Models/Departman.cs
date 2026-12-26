using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    //ID olan müşteriye departman ekle
    public class Departman
    {
        [Key]
        public int DepartmanID { get; set; }

        public string? DepartmanAdi { get; set; }
        public string? YetkiliKisi { get; set; }
        public string? Telefon { get; set; }
        public string? DahiliNo { get; set; }
        public string? Gsm { get; set; }
        public string? Email { get; set; }
        public int MusteriID  { get; set; }

        [ForeignKey("MusteriID")]
        public Musteri? Musteri { get; set; }
}
}
