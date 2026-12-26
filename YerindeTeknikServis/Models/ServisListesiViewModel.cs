namespace YerindeTeknikServis.Models
{
    public class ServisListesiViewModel
    {
        public int ServisID { get; set; }
        public DateTime? DateTime { get; set; }
        public string? MusteriAdi { get; set; }
        public string? DepartmanAdi { get; set; }
        public string? UrunMarkasi { get; set; }
        public string? ServisDurumAdi { get; set; }
        public string? KategoriServisTypeAdi { get; set; }
    }
}
