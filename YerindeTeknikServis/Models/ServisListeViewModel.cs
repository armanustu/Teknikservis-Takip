namespace YerindeTeknikServis.Models
{
    public class ServisListeViewModel
    {
        public int ServisID
        {
            get; set;
        }
        public string? ServisKonusu
        {
            get; set;
        }
        public DateTime? DateTime
        {
            get; set;
        }
        public string? MusteriAdi
        {
            get; set;
        }
        public string? DepartmanAdi
        {
            get; set;
        }
        public string? KategoriServisTypeAdi
        {
            get; set;
        }
        public string? ServisDurumAdi
        {
            get; set;
        }
    }   
}
