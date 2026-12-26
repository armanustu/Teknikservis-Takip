using Microsoft.EntityFrameworkCore.Metadata;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    //bir servis açılır aken bir müşteriID bağlı olarak servis açılır
    public class Servis
    {
        [Key]
        [Display(Name = "Servis ID")]
        public int ServisID { get; set; }

        [Display(Name = "Servis Tarihi ve Saati")]
        public DateTime? DateTime { get; set; }

        [Display(Name = "Müşteri ID")]
        [Required(ErrorMessage = "Müşteri seçimi zorunludur")]
        public int MusteriID { get; set; }

        [ForeignKey("MusteriID")]
        [Display(Name = "Müşteri")]      
        public Musteri Musteri { get; set; }

        [Required(ErrorMessage = "Servis konusu zorunludur")]
        [Display(Name = "Servis Konusu")]
        public string? ServisKonusu { get; set; }

        [Required(ErrorMessage = "Servis konusu zorunludur")]
        [Display(Name = "Servis Açıklaması")]
        public string? ServisAciklamasi { get; set; }

        [Display(Name = "Ürün İncelemesi")]
        public string? UrunIncelemesi { get; set; }

        [Display(Name = "Teslim Alınan Aksesuarlar")]
        public string? TeslimAlinanAksesuar { get; set; }

        [Display(Name = "Servis Durumu ID")]
        public int? ServisDurumID { get; set; }

        [ForeignKey("ServisDurumID")]
        [Display(Name = "Servis Durumu")]
        public ServisDurum? ServisDurum { get; set; }

        [Display(Name = "Servis Tipi ID")]
        public int? ServisTypeID { get; set; }

        [ForeignKey("ServisTypeID")]
        [Display(Name = "Servis Tipi")]
        public KategoriServisType? KategoriServisType { get; set; }

        [Display(Name = "Ücretlendirmeler")]
        public ICollection<Ucretlendirme>? Ucretlendirmeler { get; set; } = new List<Ucretlendirme>();

        [Display(Name = "Aşamalar")]
        public ICollection<Asama>? Asamalar { get; set; } = new List<Asama>();

        [Display(Name = "Departman ID")]
        public int? DepartmanID { get; set; }

        [ForeignKey("DepartmanID")]
        [Display(Name = "Departman")]
        public Departman? Departman { get; set; }

        public int? UrunID { get; set; }

        [ForeignKey("UrunID")]
        public Urun? Urun { get; set; }

        // Çoktan çoğa ilişki
        public ICollection<ServisIslemPersonel> ServisIslemPersoneller { get; set; } = new List<ServisIslemPersonel>();
        // Yeni alan

        public string? ApplicationUserId { get; set; }  
  
        public ApplicationUser? ApplicationUser { get; set; }

        public string? TeslimEdenUserID { get; set; }


    }
}
