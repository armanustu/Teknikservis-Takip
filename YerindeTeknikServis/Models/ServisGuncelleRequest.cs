namespace YerindeTeknikServis.Models
{
    public class ServisGuncelleRequest
    {
        public int ServisID { get; set; }
        public DateTime? DateTime { get; set; }
        public string? ServisKonusu { get; set; }
        public string? ServisAciklamasi { get; set; }
        public int? ServisDurumID { get; set; }
        public int? ServisTypeID { get; set; }
        public int? DepartmanID { get; set; }
        public string? UrunIncelemesi { get; set; }
        public string? TeslimAlinanAksesuar { get; set; }

        // Müşteri bilgileri
        public string? MusteriAdi { get; set; }
        public string? MusteriTelefon { get; set; }
        public string? MusteriGsm { get; set; }
        public string? MusteriAdres { get; set; }

        // Ürün bilgileri
        public string? UrunMarkasi { get; set; }
        public string? UrunModeli { get; set; }
        public string? UrunSeriNo { get; set; }
    }
}
