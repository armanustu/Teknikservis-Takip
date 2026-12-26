using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AsamaController : Controller
    {
        //265test2
      
        private readonly ApplicationDbContext _context;

        public AsamaController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        // Partial view'ı döndüren action metodu
        [HttpGet]
        public async Task<IActionResult> GetServisAsamalari(int servisId)
        {
            var asamalar = await _context.Asamalar//Asamalar AspplicationUser içerir.AplicationUser Servis içerir.ServisteKategoriServisType içerir
                .Include(a => a.ApplicationUser)
                .Include(a => a.Servis)
                    .ThenInclude(s => s.ServisDurum)
                .Include(a => a.Servis)
                    .ThenInclude(s => s.KategoriServisType)
                .Where(a => a.ServisID == servisId)
                .OrderByDescending(a => a.AsamaDateTime)
                .ToListAsync();

            return PartialView("_AsamaListesi", asamalar);
        }

        // Yeni aşama ekleme
        [HttpPost]
        public async Task<IActionResult> AddAsama(int servisId, string asamaAciklama, bool gizle = false)
        {
            if (string.IsNullOrEmpty(asamaAciklama))
            {
                return BadRequest("Aşama açıklaması boş olamaz.");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var asama = new Asama
            {
                ServisID = servisId,
                AsamaAciklama = asamaAciklama,
                AsamaDateTime = DateTime.Now,
                ApplicationUserId = userId,
                Gizle = gizle
            };

            await _context.Asamalar.AddAsync(asama);
            await _context.SaveChangesAsync();

            return Ok(new { success = true, asamaId = asama.AsamaID });
        }

        // Aşama güncelleme
        [HttpPost]
        public async Task<IActionResult> UpdateAsama(int asamaId, string asamaAciklama, bool gizle = false)
        {
            if (string.IsNullOrEmpty(asamaAciklama))
            {
                return BadRequest("Aşama açıklaması boş olamaz.");
            }

            var asama = await _context.Asamalar.FindAsync(asamaId);

            if (asama == null)
            {
                return NotFound("Aşama bulunamadı.");
            }

            asama.AsamaAciklama = asamaAciklama;
            asama.Gizle = gizle;

            _context.Asamalar.Update(asama);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        // Aşama silme
        [HttpPost]
        public async Task<IActionResult> DeleteAsama(int asamaId)
        {
            var asama = await _context.Asamalar.FindAsync(asamaId);

            if (asama == null)
            {
                return NotFound("Aşama bulunamadı.");
            }

            _context.Asamalar.Remove(asama);
            await _context.SaveChangesAsync();

            return Ok(new { success = true });
        }

        // Detay sayfası (Varsayılan olarak servis aşamalarını yüklemez, bunun için Ajax kullanılacak)
        public async Task<IActionResult> ServisDetay(int id)
        {
            var servis = await _context.Servisler
                .Include(s => s.Musteri)
                .Include(s => s.ServisDurum)
                .Include(s => s.KategoriServisType)
                .Include(s => s.Departman)
                .Include(s => s.Urun)
                .FirstOrDefaultAsync(s => s.ServisID == id);

            if (servis == null)
            {
                return NotFound();
            }

            return View(servis);
        }


    }
}
