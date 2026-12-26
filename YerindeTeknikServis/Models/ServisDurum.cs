using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    // Servis Durumu:Teknik serviste garantide hazır işlemde onay beleyen,yada Veri Kurtarma
    // (garanti,hazır,islemde onay bekleyen gibi bilgiler)

    public class ServisDurum
    {
        [Key]
        [Display(Name = "Servis Durum ID")]
        public int ServisDurumID { get; set; }

        [Display(Name = "Servis Durumu")]
        public string? ServisDurumAdi { get; set; }
       

        [Display(Name = "Servisler")]
        public ICollection<Servis>? Servisler { get; set; } = new List<Servis>();
    }
}
