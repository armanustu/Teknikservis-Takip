using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    public class Asama
    {
        [Key]
        public int AsamaID { get; set; }

        [Display(Name = "Aşama Açıklaması")]
        public string? AsamaAciklama { get; set; }

        [Display(Name = "Servis ID")]
        public int? ServisID { get; set; }

        [ForeignKey("ServisID")]
        public Servis? Servis { get; set; }

        [Display(Name = "Aşama Tarihi")]
        public DateTime? AsamaDateTime { get; set; }

        [Display(Name = "Kullanıcı")]
        public string? ApplicationUserId { get; set; }

        [ForeignKey("ApplicationUserId")]
        public ApplicationUser? ApplicationUser { get; set; }

        [Display(Name = "Servis Raporunda Gösterilsin mi?")]
        public bool Gizle { get; set; }
    }

}
