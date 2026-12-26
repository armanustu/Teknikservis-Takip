using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class SDBilisimRaporViewModel
    {
        [Display(Name = "Servis No")]
        public int ServisNo { get; set; }

        [Display(Name = "Müşteri No")]
        public int MusteriNo { get; set; }

        [Display(Name = "Müşteri Adı")]
        public string? MusteriAdi { get; set; }

        [Display(Name = "Departman Adı")]
        public string? DepartmanAdi { get; set; }

        [Display(Name = "Yetkili Kişi")]
        public string? YetkiliKisi { get; set; }

        [Display(Name = "Müşteri Adres")]
        public string? MusteriAdres { get; set; }

        [Display(Name = "Telefon")]
        public string? Telefon { get; set; }

        [Display(Name = "GSM")]
        public string? Gsm { get; set; }

        [Display(Name = "Dahili No")]
        public string? DahiliNo { get; set; }

        [Display(Name = "Servis Konusu")]
        public string? ServisKonusu { get; set; }

        [Display(Name = "Servis Açıklaması")]
        public string? ServisAciklamasi { get; set; }

        [Display(Name = "Teslim Alınan Aksesuar")]
        public string? TeslimAlinanAksesuar { get; set; }

        [Display(Name = "Ürün Markası")]
        public string? UrunMarkasi { get; set; }

        [Display(Name = "Ürün Seri No")]
        public string? UrunSeriNo { get; set; }

        [Display(Name = "Servis Durum Adı")]
        public string? ServisDurumAdi { get; set; }

        [Display(Name = "Ürün Tanımları")]
        public List<UrunTanimViewModel>? UrunTanimlari { get; set; } = new List<UrunTanimViewModel>();

        [Display(Name = "Aşamalar")]
        public List<AsamaVievModel>? Asamalar { get; set; } = new List<AsamaVievModel>();

        [Display(Name = "İşlem Yapan Personeller")]
        public List<PersonelViewModel>? IslemYapanPersoneller { get; set; } = new List<PersonelViewModel>();
    }
}

