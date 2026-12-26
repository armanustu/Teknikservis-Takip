using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class AsamaVievModel
    {
        [Display(Name = "Aşama Tarihi")]
        public DateTime? AsamaDateTime { get; set; }

        [Display(Name = "Personel Adı")]
        public string? PersonelAdi { get; set; }

        [Display(Name = "Aşama Açıklama")]
        public string? AsamaAciklama { get; set; }
    }
}