using Microsoft.Build.Evaluation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{

    public class Tahsilatlar
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TahsilatID { get; set; }

        public string? TahsilatAciklamasi { get; set; }

        public int TahsilatDurumID { get; set; } // foreign key
        [ForeignKey("TahsilatDurumID")]
        public TahsilatDurumuTip? TahsilatDurumu { get; set; }

        public int ServisID { get; set; }
        [ForeignKey("ServisID")]
        public Servis? Servis
        {
            get; set;

        }
    }
}
