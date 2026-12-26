namespace YerindeTeknikServis.Models
{
    public class ServisDetayViewModel
    {
        public int? ServisTypeID { get; set; } // Seçilen ID
        public List<KategoriServisType> KategoriServisTipleri { get; set; } = new();
    }
}
