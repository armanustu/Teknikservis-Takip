namespace YerindeTeknikServis.Models
{
    public class ServisViewModel
    {
        public int ServisID { get; set; }
        public string MusteriAdi { get; set; }
        public string? ServisKonusu { get; set; }
        public string? ServisDurumu { get; set; }
        public DateTime? Tarih { get; set; }
        public string? YetkiliKisi { get; set; }
        //işlem yapan personel
        public string? ilgilenenpersonelAdi { get; set; }
    }

}
