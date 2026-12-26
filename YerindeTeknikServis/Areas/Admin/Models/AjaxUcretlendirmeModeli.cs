using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Areas.Admin.Models
{
    public class AjaxUcretlendirmeModeli
    {
        public string? UrunSeriNo { get; set; }
        public int? UrunTipID { get; set; }
        public string? UrunTanimi { get; set; }
        public string? UrunModeli { get; set; }
        public int? ParaTipID { get; set; }
        public int? KdvTipID { get; set; }
        public int? ServisID { get; set; }
        public string? AlisFiyati { get; set; }
        public string? SatisFiyati { get; set; }
        public bool ServisRaporundaGizle { get; set; }
    }
}
