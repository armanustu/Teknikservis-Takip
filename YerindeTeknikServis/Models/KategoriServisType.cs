using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Models
{
    //Teknik Servis,VeriKurtarma
    public class KategoriServisType
    {
        [Key]
        public int ServisTypeID { get; set; }

        [Display(Name = "Kategori Servis Adı")]
        public string? KategoriServisTypeAdi { get; set; }

        [Display(Name = "Servisler")]
        public ICollection<Servis>? Servisler { get; set; } = new List<Servis>();
    }
}


