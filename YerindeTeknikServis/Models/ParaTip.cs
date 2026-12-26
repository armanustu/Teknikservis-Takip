using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    //TL,Euro
    using System.ComponentModel.DataAnnotations;

    public class ParaTip
    {
        [Key]
        [Display(Name = "Para Tipi ID")]
        public int ParaTipID { get; set; }

        [Display(Name = "Para Tipi")]
        public string? ParaTipAdi { get; set; }
    }

}
