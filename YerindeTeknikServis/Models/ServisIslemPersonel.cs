using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace YerindeTeknikServis.Models
{
    public class ServisIslemPersonel
    {
        [Key]
        public int ServisIslemPersonelID { get; set; }

        public int ServisID { get; set; }

        [ForeignKey(nameof(ServisID))]
        public Servis Servis { get; set; }

        public string ApplicationUserId { get; set; }

        public ApplicationUser ApplicationUser { get; set; }
    }
}
