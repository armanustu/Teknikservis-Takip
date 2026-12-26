namespace YerindeTeknikServis.Models
{
    public class KategoriServisMenuViewModel
    {
        public int ServisTypeID { get; set; }
        public string? KategoriServisTypeAdi { get; set; }
        public List<ServisDurumCountViewModel> Durumlar { get; set; } = new();
    }
}
