using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YerindeTeknikServis.Models
{
    [Table("TahsilatDurumuTipler")]
    public class TahsilatDurumuTip
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TahsilatDurumID { get; set; }
        public string DurumAdi { get; set; } = string.Empty;
    }
}
