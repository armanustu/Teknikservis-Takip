using Microsoft.AspNetCore.Mvc.Rendering;

namespace YerindeTeknikServis.Models
{
    public class MusteriAyrintiViewModel
    {
     
            public Musteri Musteri { get; set; }
            public List<MusteriIletisim>? IletisimBilgileri { get; set; }
            public List<Departman>? Departmanlar { get; set; }
            public List<Urun>? Urunler { get; set; }
            public List<Servis>? Servisler { get; set; }

            // Dropdown için kayıt tipi listesi
            public SelectList? KayitTipleri { get; set; }

            // Seçili kayıt tipi
            public int? SeciliKayitTipiID { get; set; }
        

    }
}
