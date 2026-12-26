using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class PersonelViewModel
    {
        [Display(Name = "Personel Adı")]
        public string? PersonelAdi { get; set; }
    }
}
