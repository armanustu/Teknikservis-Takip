namespace YerindeTeknikServis.Models
{
    public class ServisDurumGrupluViewModel
    {
        public int ServisDurumID { get; set; }
        public List<Servis> Servisler { get; set; } = new();
    }
}
