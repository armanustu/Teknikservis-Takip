using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YerindeTeknikServis.Data;
using YerindeTeknikServis.Models;

namespace YerindeTeknikServis.ViewComponents
{
    [ViewComponent(Name = "TeknikServisDurumAnasayfa")]
    public class TeknikServisAnasayfaViewComponent :ViewComponent
    {
        private readonly ApplicationDbContext _context;
        public TeknikServisAnasayfaViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }
     
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var servisDurumlar = await _context.ServisDurumlar
                .Where(sd => sd.ServisDurumID == 1 || sd.ServisDurumID == 4 || sd.ServisDurumID == 5)
                .Select(sd => new ServisDurumDTO
                {
                    ServisDurumID = sd.ServisDurumID,
                    ServisDurumAdi = sd.ServisDurumAdi,
                    ServisSayisi = sd.Servisler.Count()
                })
                .ToListAsync();

            return View(servisDurumlar);
        }

    }
}
