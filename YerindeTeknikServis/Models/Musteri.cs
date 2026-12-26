using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Models
{
    
    public class Musteri
    {
        [Key]
        [Display(Name = "Müşteri ID")]
        public int MusteriID { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        public DateTime? KayitTarihi { get; set; }

        [Display(Name = "Müşteri Adı")]
        [Required(ErrorMessage = "Müşteri adı zorunludur.")] // Added Required validation
        public string? MusteriAdi { get; set; }

        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        [Display(Name = "GSM")]
        [Required(ErrorMessage = "GSM zorunludur.")] // Added Required validation
        public string? Gsm { get; set; }

        [Display(Name = "İl")]
        public string? MusteriIl { get; set; }

        [Display(Name = "İlçe")]
        public string? MusteriIlce { get; set; }

        [Display(Name = "Adres")]
        public string? MusteriAdres { get; set; }

        // Fix: Remove the duplicate KayitNo property or rename it properly
        // [Display(Name = "Kayıt Tarihi")]
        // public DateTime? KayitNo { get; set; }

        [Display(Name = "TC Kimlik No")]
        public string? MusteriTcNo { get; set; }

        [Display(Name = "İletişim Bilgileri")]
        public ICollection<MusteriIletisim>? MusteriIletisims { get; set; } = new List<MusteriIletisim>();

        [Display(Name = "Kayıt Tipi ID")]
        public int? KayitTipiID { get; set; }

        [ForeignKey("KayitTipiID")]
        [Display(Name = "Kayıt Tipi")]
        public KayitTipi? KayitTipi { get; set; }

        [Display(Name = "Servisler")]
        public ICollection<Servis>? Servisler { get; set; } = new List<Servis>();

        [Display(Name = "Departmanlar")]
        public ICollection<Departman>? Departmanlar { get; set; } = new List<Departman>();

        [Display(Name = "Ürünler")]
        public ICollection<Urun>? Urunler { get; set; } = new List<Urun>();

        // Add a property to track if the customer is active
        public bool AktifMi { get; set; } = true;
    }
}











